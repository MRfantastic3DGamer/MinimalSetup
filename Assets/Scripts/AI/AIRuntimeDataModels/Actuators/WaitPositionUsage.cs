using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using AI.GOAP.Actions.Actuator;
using Character;
using ProjectDawn.Navigation;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace AI.GOAP.Actions.Actuator.Wait
{
    public enum WaitPositionUsagePhase : byte
    {
        Approach = 0,
        Face,
        ReadyToWait,
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct WaitPositionUsageVariables : IActuatorVariableState
    {
        public WaitPositionUsagePhase Phase;

        public float3 CurrentDestination;
        public float TimeSinceDestinationUpdate;
        public bool IsNavigating;
        public bool HasReachedApproach;
        public float LastDistanceToTarget;

        public static WaitPositionUsageVariables Default => new()
        {
            Phase = WaitPositionUsagePhase.Approach,
            CurrentDestination = float3.zero,
            TimeSinceDestinationUpdate = 0f,
            IsNavigating = false,
            HasReachedApproach = false,
            LastDistanceToTarget = float.MaxValue,
        };
    }

    /// <summary>
    /// Reusable prep pipeline: query position → approach → face → ready for idle wait.
    /// </summary>
    [BurstCompile]
    public struct WaitPositionUsage
    {
        [BurstCompile]
        public static void OnEnter(ref WaitPositionUsageVariables variables)
        {
            variables = WaitPositionUsageVariables.Default;
        }

        [BurstCompile]
        public static void Tick(
            float deltaTime,
            in WaitApproachConfig config,
            ref WaitPositionUsageVariables variables,
            in DynamicBuffer<QueryResultBufferElement> queryResults,
            ref AgentBody agentBody,
            ref CharacterInput characterInput,
            in float3 currentPosition,
            in quaternion currentRotation)
        {
            if (config.QueryDefinitionIndex == ActuatorQueryBinding.InvalidQueryDefinitionIndex ||
                config.QueryDefinitionIndex >= queryResults.Length)
            {
                variables.Phase = WaitPositionUsagePhase.ReadyToWait;
                return;
            }

            var queryResult = queryResults[config.QueryDefinitionIndex].Result;
            if (!queryResult.TryGetPosition(out float3 targetPosition))
            {
                variables.Phase = WaitPositionUsagePhase.ReadyToWait;
                return;
            }

            float approachStop = math.max(config.StoppingDistance, 0.01f);
            float destInterval = math.max(config.DestinationUpdateInterval, 0.01f);

            switch (variables.Phase)
            {
                case WaitPositionUsagePhase.Approach:
                    TickApproach(
                        deltaTime,
                        in config,
                        ref variables,
                        targetPosition,
                        approachStop,
                        destInterval,
                        ref agentBody,
                        ref characterInput,
                        currentPosition);
                    break;

                case WaitPositionUsagePhase.Face:
                    TickFace(
                        in config,
                        ref variables,
                        in queryResult,
                        ref agentBody,
                        ref characterInput,
                        currentRotation);
                    break;

                case WaitPositionUsagePhase.ReadyToWait:
                    break;
            }
        }

        [BurstCompile]
        private static void TickApproach(
            float deltaTime,
            in WaitApproachConfig config,
            ref WaitPositionUsageVariables variables,
            in float3 targetPosition,
            float approachStop,
            float destInterval,
            ref AgentBody agentBody,
            ref CharacterInput characterInput,
            in float3 currentPosition)
        {
            variables.TimeSinceDestinationUpdate += deltaTime;
            float distanceToTarget = math.distance(currentPosition.xz, targetPosition.xz);
            variables.LastDistanceToTarget = distanceToTarget;

            if (distanceToTarget <= approachStop)
            {
                variables.HasReachedApproach = true;
                variables.IsNavigating = false;
                agentBody.Stop();
                characterInput.Movement = float3.zero;
                variables.Phase = WaitPositionUsagePhase.Face;
                return;
            }

            variables.HasReachedApproach = false;

            bool shouldUpdate = !variables.IsNavigating ||
                (config.TrackMovingTarget && variables.TimeSinceDestinationUpdate >= destInterval);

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
        }

        [BurstCompile]
        private static void TickFace(
            in WaitApproachConfig config,
            ref WaitPositionUsageVariables variables,
            in UtilityAIQueryResult queryResult,
            ref AgentBody agentBody,
            ref CharacterInput characterInput,
            in quaternion currentRotation)
        {
            if (!agentBody.IsStopped)
            {
                agentBody.Stop();
            }

            characterInput.Movement = float3.zero;

            if (!queryResult.TryGetRotation(out float targetYaw))
            {
                variables.Phase = WaitPositionUsagePhase.ReadyToWait;
                return;
            }

            float3 targetForward = ActuatorHelper.YawRadiansToForward(targetYaw);
            characterInput.LookDirection = targetForward;

            float3 currentForward = math.mul(currentRotation, math.forward());
            if (ActuatorHelper.IsPlanarFacingAligned(currentForward, targetForward, config.FacingAngleTolerance))
            {
                variables.Phase = WaitPositionUsagePhase.ReadyToWait;
            }
        }
    }
}
