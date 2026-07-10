using Unity.Entities;

namespace Item
{
    [InternalBufferCapacity(8)]
    public struct InventorySlotElement : IBufferElementData
    {
        public uint ItemTypeId;
        public int Count;
    }

    [InternalBufferCapacity(8)]
    public struct EquipmentSlotElement : IBufferElementData
    {
        public uint ItemTypeId;
        public byte BoneTypeId;
        public Entity VisualEntity;
    }

    /// <summary>World item ownership: Owner is null when the item is free in the world.</summary>
    public struct ItemOwnershipComponent : IComponentData
    {
        public Entity Owner;

        public bool IsOwned => Owner != Entity.Null;
    }

    /// <summary>Stable registry id for item type (from <see cref="ItemTypesConfig"/>).</summary>
    public struct ItemTypeIdComponent : IComponentData
    {
        public uint Value;
    }

    public enum EquipmentOperationKind : byte
    {
        None = 0,
        EquipFromInventory = 1,
        UnequipToInventory = 2,
        SwitchEquipment = 3,
    }

    /// <summary>Written by equip actuators at switch time; consumed by <see cref="Systems.EquipmentLifecycleSystem"/>.</summary>
    [InternalBufferCapacity(2)]
    public struct PendingEquipmentOperationElement : IBufferElementData
    {
        public EquipmentOperationKind Kind;
        public uint ItemTypeId;
        public byte BoneTypeId;
        public byte SourceBoneTypeId;
    }

    /// <summary>Baked prefab entity for runtime item spawn (indexed by ItemTypeId).</summary>
    [InternalBufferCapacity(16)]
    public struct ItemPrefabRegistryElement : IBufferElementData
    {
        public uint ItemTypeId;
        public Entity PrefabEntity;
    }

    public struct ItemPrefabRegistrySingletonTag : IComponentData
    {
    }

    /// <summary>Set after <see cref="Systems.EquipmentStartupSystem"/> finishes spawning starting equipment visuals.</summary>
    public struct EquipmentStartupComplete : IComponentData
    {
    }
}
