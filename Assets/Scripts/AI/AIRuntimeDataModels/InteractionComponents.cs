using Unity.Entities;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    public enum InteractionType : uint
    {
        // General
        None = 0,
        Eating = 1,
        Switch = 2,
        Sleeping = 3,
        
        // Player specific
        Overtake = 100,
        Door = 101,
    }

    public enum InteractionState : byte
    {
        Free = 0,
        Allocated = 1,
    }

    public enum InteractorInteractionState : byte
    {
        NotInteracting = 0,
        Requesting = 1,
        Allocated = 2,
        Active = 3,
    }

    public enum TerminationAuthority : byte
    {
        Interactor = 0,
        Interactable = 1,
    }

    public struct InteractableSlot : IBufferElementData
    {
        public Entity CurrentInteractor;
        public InteractionType Type;
        public InteractionState State;
        public TerminationAuthority Authority;

        /// <summary>
        /// Child-local interaction pose relative to the interactable.
        /// This is composed with the interactable world transform at runtime.
        /// </summary>
        public float4x4 LocalPose;
    }

    public struct InteractorState : IComponentData
    {
        public Entity TargetInteractable;
        public int TargetSlotIndex;
        public InteractionType CurrentType;
        public InteractorInteractionState Status;

        /// <summary>World pose written when a slot reservation is granted.</summary>
        public float3 ResolvedPosition;
        public float ResolvedForwardAngle;
        public InteractionState ResolvedSlotAllocationState;

        /// <summary>Set when reserving a mechanism interaction slot (before allocation completes).</summary>
        public Entity MechanismRootEntity;
        public uint MechanismSlotIdHash;
        public byte MechanismTargetStableStateId;

        public static InteractorState Empty => new()
        {
            TargetInteractable = Entity.Null,
            TargetSlotIndex = -1,
            CurrentType = InteractionType.None,
            Status = InteractorInteractionState.NotInteracting,
            ResolvedPosition = float3.zero,
            ResolvedForwardAngle = 0f,
            ResolvedSlotAllocationState = InteractionState.Free,
            MechanismRootEntity = Entity.Null,
            MechanismSlotIdHash = 0,
            MechanismTargetStableStateId = 0,
        };
    }
}
