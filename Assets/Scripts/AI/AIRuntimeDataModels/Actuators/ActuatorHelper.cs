using System.Runtime.CompilerServices;
using AI.AIRuntimeDataModels;
using Character;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace AI.GOAP.Actions.Actuator
{
    /// <summary>Burst-friendly helpers shared by actuators (query IO, interaction reservation, movement math).</summary>
    [BurstCompile]
    public static class ActuatorHelper
    {
        [BurstCompile, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryReadInteractionSlotData(
            in DynamicBuffer<QueryResultBufferElement> queryResults,
            ushort queryDefinitionIndex,
            out InteractionSlotData slotData)
        {
            if (queryDefinitionIndex == ActuatorQueryBinding.InvalidQueryDefinitionIndex ||
                queryDefinitionIndex >= queryResults.Length)
            {
                slotData = default;
                return false;
            }

            var element = queryResults[queryDefinitionIndex];
            if (element.Result.ResultType == UtilityAIResultType.InteractionSlot)
            {
                slotData = DataLayoutUtils.Unpack<InteractionSlotData>(element.Result.Packed);
                return slotData.InteractableEntity != Entity.Null;
            }

            if (element.Result.ResultType == UtilityAIResultType.MechanismInteractionSlot)
            {
                var mechanismSlot = DataLayoutUtils.Unpack<MechanismInteractionSlotResultData>(element.Result.Packed);
                if (mechanismSlot.MechanismRootEntity == Entity.Null ||
                    mechanismSlot.InteractableEntity == Entity.Null)
                {
                    slotData = default;
                    return false;
                }

                slotData = mechanismSlot.ToInteractionSlotData();
                return true;
            }

            slotData = default;
            return false;
        }

        [BurstCompile, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryReadMechanismInteractionSlotData(
            in DynamicBuffer<QueryResultBufferElement> queryResults,
            int queryDefinitionIndex,
            out MechanismInteractionSlotResultData slotData)
        {
            slotData = default;
            if (queryDefinitionIndex == ActuatorQueryBinding.InvalidQueryDefinitionIndex ||
                queryDefinitionIndex >= queryResults.Length)
            {
                return false;
            }

            var element = queryResults[queryDefinitionIndex];
            if (element.Result.ResultType != UtilityAIResultType.MechanismInteractionSlot)
            {
                return false;
            }

            slotData = DataLayoutUtils.Unpack<MechanismInteractionSlotResultData>(element.Result.Packed);
            return slotData.MechanismRootEntity != Entity.Null;
        }

        /// <summary>Query result first; falls back to granted slot pose on <see cref="InteractorState"/>.</summary>
        [BurstCompile, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryResolveInteractionSlotForPipeline(
            in DynamicBuffer<QueryResultBufferElement> queryResults,
            ushort queryDefinitionIndex,
            in InteractorState interactorState,
            in float3 currentPosition,
            out InteractionSlotData slotData)
        {
            if (TryReadInteractionSlotData(in queryResults, queryDefinitionIndex, out slotData))
            {
                return true;
            }

            return InteractionSlotResolution.TryBuildInteractionSlotData(
                in interactorState,
                in currentPosition,
                out slotData);
        }

        /// <summary>Query result first; falls back to mechanism context stored on <see cref="InteractorState"/>.</summary>
        [BurstCompile, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryResolveMechanismInteractionSlotForPipeline(
            in DynamicBuffer<QueryResultBufferElement> queryResults,
            int queryDefinitionIndex,
            in InteractorState interactorState,
            in float3 currentPosition,
            out MechanismInteractionSlotResultData slotData)
        {
            if (TryReadMechanismInteractionSlotData(in queryResults, queryDefinitionIndex, out slotData))
            {
                return true;
            }

            return InteractionSlotResolution.TryBuildMechanismInteractionSlotData(
                in interactorState,
                in currentPosition,
                out slotData);
        }

        /// <summary>
        /// Requests reservation for <paramref name="slot"/> when valid and not already holding the same non-idle request.
        /// Matches prior reserve-slot / interaction acquire behavior.
        /// </summary>
        [BurstCompile, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void BeginSlotReservationRequest(in InteractionSlotData slot, ref InteractorState interactorState)
        {
            var queriedEntity = slot.InteractableEntity;
            var slotIndex = slot.SlotIndex;
            var slotType = slot.Type;

            if (queriedEntity == Entity.Null || slotIndex == -1)
            {
                return;
            }

            if (interactorState.TargetInteractable == queriedEntity &&
                interactorState.TargetSlotIndex == slotIndex &&
                interactorState.Status != InteractorInteractionState.NotInteracting)
            {
                return;
            }

            interactorState.TargetInteractable = queriedEntity;
            interactorState.TargetSlotIndex = slotIndex;
            interactorState.CurrentType = slotType;
            interactorState.Status = InteractorInteractionState.Requesting;
        }

        [BurstCompile, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsReservationAllocatedFor(
            in InteractorState state,
            Entity interactable,
            int slotIndex)
        {
            return state.Status == InteractorInteractionState.Allocated &&
                   state.TargetInteractable == interactable &&
                   state.TargetSlotIndex == slotIndex;
        }

        /// <summary>True when this interactor still holds the slot (allocated or already active).</summary>
        [BurstCompile, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsHoldingSlotReservation(
            in InteractorState state,
            Entity interactable,
            int slotIndex)
        {
            if (state.TargetInteractable != interactable || state.TargetSlotIndex != slotIndex)
            {
                return false;
            }

            return state.Status == InteractorInteractionState.Allocated ||
                   state.Status == InteractorInteractionState.Active;
        }

        [BurstCompile, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ApplyPlanarSeekMovement(
            in float3 currentPosition,
            in float3 targetPosition,
            float stoppingDistance,
            float speedMultiplier,
            ref CharacterInput characterInput)
        {
            float3 toTarget = targetPosition - currentPosition;
            toTarget.y = 0f;

            float planarDistance = math.length(toTarget);
            if (planarDistance <= stoppingDistance)
            {
                characterInput.Movement = float3.zero;
                return;
            }

            float3 direction = toTarget / planarDistance;
            characterInput.Movement = direction * math.max(speedMultiplier, 0f);
        }

        [BurstCompile, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 YawRadiansToForward(float yawRadians) =>
            new float3(math.sin(yawRadians), 0f, math.cos(yawRadians));

        [BurstCompile, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsPlanarFacingAligned(
            in float3 currentForward,
            in float3 targetForward,
            float maxAngleRadians)
        {
            float3 currentPlanar = new float3(currentForward.x, 0f, currentForward.z);
            float3 targetPlanar = new float3(targetForward.x, 0f, targetForward.z);
            if (math.lengthsq(currentPlanar) < 1e-6f || math.lengthsq(targetPlanar) < 1e-6f)
            {
                return false;
            }

            currentPlanar = math.normalize(currentPlanar);
            targetPlanar = math.normalize(targetPlanar);
            float minDot = math.cos(math.max(maxAngleRadians, 0.01f));
            return math.dot(currentPlanar, targetPlanar) >= minDot;
        }
    }
}
