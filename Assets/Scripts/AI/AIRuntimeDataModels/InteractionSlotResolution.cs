using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace AI.AIRuntimeDataModels
{
    /// <summary>Builds interaction slot data from granted <see cref="InteractorState"/>.</summary>
    public static class InteractionSlotResolution
    {
        public static void WriteResolvedWorldPose(
            ref InteractorState state,
            in float3 worldPosition,
            float forwardAngle,
            InteractionState slotAllocationState)
        {
            state.ResolvedPosition = worldPosition;
            state.ResolvedForwardAngle = forwardAngle;
            state.ResolvedSlotAllocationState = slotAllocationState;
        }

        public static void WriteMechanismContext(
            ref InteractorState state,
            in MechanismInteractionSlotResultData mechanismSlot)
        {
            state.MechanismRootEntity = mechanismSlot.MechanismRootEntity;
            state.MechanismSlotIdHash = mechanismSlot.SlotIdHash;
            state.MechanismTargetStableStateId = mechanismSlot.TargetStableStateId;
        }

        public static void ClearMechanismContext(ref InteractorState state)
        {
            state.MechanismRootEntity = Entity.Null;
            state.MechanismSlotIdHash = 0;
            state.MechanismTargetStableStateId = 0;
        }

        public static bool TryComputeWorldPose(
            in LocalTransform hostTransform,
            in InteractableSlot slot,
            out float3 worldPosition,
            out float forwardAngle)
        {
            var parentWorldPose = float4x4.TRS(
                hostTransform.Position,
                hostTransform.Rotation,
                new float3(hostTransform.Scale));
            var slotWorldPose = math.mul(parentWorldPose, slot.LocalPose);
            worldPosition = slotWorldPose.c3.xyz;
            var slotForward = math.normalizesafe(slotWorldPose.c2.xyz, new float3(0f, 0f, 1f));
            forwardAngle = math.atan2(slotForward.x, slotForward.z);
            return true;
        }

        public static bool TryBuildInteractionSlotData(
            in InteractorState state,
            in float3 queryPosition,
            out InteractionSlotData slotData)
        {
            slotData = default;
            if (state.TargetInteractable == Entity.Null || state.TargetSlotIndex < 0)
            {
                return false;
            }

            if (state.Status != InteractorInteractionState.Allocated &&
                state.Status != InteractorInteractionState.Active)
            {
                return false;
            }

            float dist = math.distance(queryPosition, state.ResolvedPosition);
            slotData = new InteractionSlotData
            {
                Header = new EntityHeader
                {
                    Position = state.ResolvedPosition,
                    Distance = dist,
                    ID = state.TargetInteractable.Index,
                },
                ForwardAngle = state.ResolvedForwardAngle,
                SlotIndex = state.TargetSlotIndex,
                Type = state.CurrentType,
                SlotAllocationState = state.ResolvedSlotAllocationState,
                InteractionState = state.Status == InteractorInteractionState.Active
                    ? InteractorInteractionState.Active
                    : InteractorInteractionState.NotInteracting,
                InteractableEntity = state.TargetInteractable,
            };
            return true;
        }

        public static bool TryBuildMechanismInteractionSlotData(
            in InteractorState state,
            in float3 queryPosition,
            out MechanismInteractionSlotResultData slotData)
        {
            slotData = default;
            if (!TryBuildInteractionSlotData(in state, in queryPosition, out var interactionSlot))
            {
                return false;
            }

            if (state.MechanismRootEntity == Entity.Null)
            {
                return false;
            }

            slotData = new MechanismInteractionSlotResultData
            {
                Header = interactionSlot.Header,
                ForwardAngle = interactionSlot.ForwardAngle,
                SlotIndex = interactionSlot.SlotIndex,
                Type = interactionSlot.Type,
                SlotAllocationState = interactionSlot.SlotAllocationState,
                InteractionState = interactionSlot.InteractionState,
                InteractableEntity = interactionSlot.InteractableEntity,
                SlotIdHash = state.MechanismSlotIdHash,
                TargetStableStateId = state.MechanismTargetStableStateId,
                MechanismIdHash = 0,
                MechanismRootEntity = state.MechanismRootEntity,
            };
            return true;
        }
    }
}
