using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using Character;
using ProjectDawn.Navigation;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace AI.GOAP.Actions.Actuator.Interact
{
    public enum InteractionSlotUsagePhase : byte
    {
        RequestOrRefreshSlot = 0,
        WaitAllocated,
        ApproachSlot,
        SnapAndFace,
        ActiveInteraction,
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct InteractionSlotUsageVariables : IActuatorVariableState
    {
        public InteractionSlotUsagePhase Phase;

        public float3 CurrentDestination;
        public float TimeSinceDestinationUpdate;
        public bool IsNavigating;
        public bool HasReachedApproach;
        public float LastDistanceToTarget;

        public static InteractionSlotUsageVariables Default => new()
        {
            Phase = InteractionSlotUsagePhase.RequestOrRefreshSlot,
            CurrentDestination = float3.zero,
            TimeSinceDestinationUpdate = 0f,
            IsNavigating = false,
            HasReachedApproach = false,
            LastDistanceToTarget = float.MaxValue,
        };
    }

    /// <summary>
    /// Reusable slot pipeline: query slot → <see cref="InteractorState"/> reservation → approach → snap/facing → active interaction.
    /// </summary>
    [BurstCompile]
    public struct InteractionSlotUsage
    {
        [BurstCompile]
        public static void OnEnter(
            ref InteractionSlotUsageVariables variables,
            ref AgentBody agentBody,
            ref CharacterInput characterInput)
        {
            variables = InteractionSlotUsageVariables.Default;
            if (!agentBody.IsStopped)
            {
                agentBody.Stop();
            }

            characterInput.Movement = float3.zero;
        }

        [BurstCompile]
        public static ActuatorTickResult Tick(
            float deltaTime,
            in InteractionSlotUsageConfig config,
            ref InteractionSlotUsageVariables variables,
            in DynamicBuffer<QueryResultBufferElement> queryResults,
            ref AgentBody agentBody,
            ref CharacterInput characterInput,
            ref InteractorState interactorState,
            in float3 currentPosition)
        {
            var result = new ActuatorTickResult
            {
                PreventInterruption = false,
                IsComplete = false,
            };

            float approachStop = math.max(config.ApproachStoppingDistance, 0.01f);
            float snapStop = math.max(config.SnapStoppingDistance, 0.01f);
            float destInterval = math.max(config.DestinationUpdateInterval, 0.01f);

            if (!ActuatorHelper.TryResolveInteractionSlotForPipeline(
                    in queryResults,
                    config.QueryDefinitionIndex,
                    in interactorState,
                    currentPosition,
                    out var slot))
            {
                characterInput.Movement = float3.zero;
                if (!agentBody.IsStopped)
                {
                    agentBody.Stop();
                }

                result.IsComplete = variables.Phase == InteractionSlotUsagePhase.ApproachSlot ||
                                    variables.Phase == InteractionSlotUsagePhase.SnapAndFace ||
                                    variables.Phase == InteractionSlotUsagePhase.ActiveInteraction;
                return result;
            }

            switch (variables.Phase)
            {
                case InteractionSlotUsagePhase.RequestOrRefreshSlot:
                    if (ActuatorHelper.TryReadMechanismInteractionSlotData(
                            in queryResults,
                            config.QueryDefinitionIndex,
                            out var mechanismSlot))
                    {
                        InteractionSlotResolution.WriteMechanismContext(ref interactorState, in mechanismSlot);
                    }
                    else
                    {
                        InteractionSlotResolution.ClearMechanismContext(ref interactorState);
                    }

                    ActuatorHelper.BeginSlotReservationRequest(in slot, ref interactorState);
                    if (!agentBody.IsStopped)
                    {
                        agentBody.Stop();
                    }

                    characterInput.Movement = float3.zero;
                    variables.Phase = InteractionSlotUsagePhase.WaitAllocated;
                    break;

                case InteractionSlotUsagePhase.WaitAllocated:
                    if (!agentBody.IsStopped)
                    {
                        agentBody.Stop();
                    }

                    characterInput.Movement = float3.zero;
                    ActuatorHelper.BeginSlotReservationRequest(in slot, ref interactorState);

                    if (ActuatorHelper.IsReservationAllocatedFor(in interactorState, slot.InteractableEntity, slot.SlotIndex))
                    {
                        variables.Phase = InteractionSlotUsagePhase.ApproachSlot;
                        variables.CurrentDestination = slot.Position;
                        variables.TimeSinceDestinationUpdate = 0f;
                        variables.IsNavigating = false;
                        variables.HasReachedApproach = false;
                        variables.LastDistanceToTarget = math.distance(currentPosition, slot.Position);
                    }

                    break;

                case InteractionSlotUsagePhase.ApproachSlot:
                    if (!ActuatorHelper.IsHoldingSlotReservation(in interactorState, slot.InteractableEntity, slot.SlotIndex))
                    {
                        result.IsComplete = true;
                        break;
                    }

                    variables.TimeSinceDestinationUpdate += deltaTime;
                    float3 targetPosition = slot.Position;
                    float distanceToTarget = math.distance(currentPosition, targetPosition);
                    variables.LastDistanceToTarget = distanceToTarget;

                    if (distanceToTarget <= approachStop)
                    {
                        if (!variables.HasReachedApproach)
                        {
                            variables.HasReachedApproach = true;
                            variables.IsNavigating = false;
                            agentBody.Stop();
                        }

                        characterInput.Movement = float3.zero;
                        variables.Phase = InteractionSlotUsagePhase.SnapAndFace;
                        break;
                    }

                    variables.HasReachedApproach = false;

                    bool shouldUpdate = !variables.IsNavigating ||
                        (config.TrackMovingTarget &&
                         variables.TimeSinceDestinationUpdate >= destInterval);

                    if (shouldUpdate)
                    {
                        float destinationDelta = math.distance(variables.CurrentDestination, targetPosition);
                        if (destinationDelta > 0.1f || !variables.IsNavigating)
                        {
                            variables.CurrentDestination = targetPosition;
                            variables.TimeSinceDestinationUpdate = 0f;
                            variables.IsNavigating = true;

                            if (!config.UseDirectMovementInput)
                            {
                                agentBody.SetDestination(targetPosition);
                            }
                            else if (!agentBody.IsStopped)
                            {
                                agentBody.Stop();
                            }
                        }
                    }

                    if (!config.UseDirectMovementInput)
                    {
                        characterInput.Movement = float3.zero;
                    }
                    else
                    {
                        ActuatorHelper.ApplyPlanarSeekMovement(
                            currentPosition,
                            targetPosition,
                            approachStop,
                            config.SpeedMultiplier,
                            ref characterInput);
                    }

                    break;

                case InteractionSlotUsagePhase.SnapAndFace:
                    if (!ActuatorHelper.IsHoldingSlotReservation(in interactorState, slot.InteractableEntity, slot.SlotIndex))
                    {
                        result.IsComplete = true;
                        break;
                    }

                    targetPosition = slot.Position;
                    distanceToTarget = math.distance(currentPosition, targetPosition);

                    if (!agentBody.IsStopped)
                    {
                        agentBody.Stop();
                    }

                    if (distanceToTarget > snapStop)
                    {
                        ActuatorHelper.ApplyPlanarSeekMovement(
                            currentPosition,
                            targetPosition,
                            snapStop,
                            config.SpeedMultiplier,
                            ref characterInput);
                        characterInput.LookDirection = slot.ForwardNormal;
                    }
                    else
                    {
                        characterInput.Movement = float3.zero;
                        characterInput.LookDirection = slot.ForwardNormal;
                        interactorState.Status = InteractorInteractionState.Active;
                        variables.Phase = InteractionSlotUsagePhase.ActiveInteraction;
                    }

                    break;

                case InteractionSlotUsagePhase.ActiveInteraction:
                    if (!ActuatorHelper.IsHoldingSlotReservation(in interactorState, slot.InteractableEntity, slot.SlotIndex))
                    {
                        result.IsComplete = true;
                        break;
                    }

                    if (!agentBody.IsStopped)
                    {
                        agentBody.Stop();
                    }

                    characterInput.Movement = float3.zero;
                    characterInput.LookDirection = slot.ForwardNormal;
                    interactorState.Status = InteractorInteractionState.Active;
                    break;
            }

            return result;
        }

        [BurstCompile]
        public static void OnExit(ref InteractorState interactorState, ref CharacterInput characterInput, ref AgentBody agentBody)
        {
            interactorState = InteractorState.Empty;
            characterInput.Movement = float3.zero;
            if (!agentBody.IsStopped)
            {
                agentBody.Stop();
            }
        }
    }
}
