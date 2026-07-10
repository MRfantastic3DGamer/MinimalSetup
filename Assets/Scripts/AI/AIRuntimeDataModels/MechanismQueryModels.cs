using System.Runtime.InteropServices;
using Unity.Entities;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    public enum MechanismQueryMode : byte
    {
        MechanismState = 0,
        InteractionSlot = 1,
    }

    public enum MechanismPhaseResult : byte
    {
        Stable = 0,
        Transitioning = 1,
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct MechanismQueryData
    {
        public uint MechanismIdHash;
        public MechanismQueryMode Mode;
        public uint SlotIdHash;
        public InteractionType TypeFilter;
        public bool InLineOfSight;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct MechanismResultData
    {
        public bool IsValid;
        public byte StableStateId;
        public MechanismPhaseResult Phase;
        public byte TargetStableStateId;
        public uint MechanismIdHash;
        public Entity MechanismRootEntity;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct MechanismInteractionSlotResultData
    {
        public EntityHeader Header;
        public float ForwardAngle;
        public int SlotIndex;
        public InteractionType Type;
        public InteractionState SlotAllocationState;
        public InteractorInteractionState InteractionState;
        public Entity InteractableEntity;
        public uint SlotIdHash;
        public byte TargetStableStateId;
        public uint MechanismIdHash;
        public Entity MechanismRootEntity;

        public float3 Position => Header.Position;
        public float Distance => Header.Distance;
        public int ID => Header.ID;
        public float3 ForwardNormal => new float3(math.sin(ForwardAngle), 0f, math.cos(ForwardAngle));

        public InteractionSlotData ToInteractionSlotData()
        {
            return new InteractionSlotData
            {
                Header = Header,
                ForwardAngle = ForwardAngle,
                SlotIndex = SlotIndex,
                Type = Type,
                SlotAllocationState = SlotAllocationState,
                InteractionState = InteractionState,
                InteractableEntity = InteractableEntity,
            };
        }
    }
}
