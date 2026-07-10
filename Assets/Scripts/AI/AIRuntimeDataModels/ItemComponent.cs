using AI.Sensor.Data;
using Unity.Entities;

namespace AI.Sensor.Components
{
    /// <summary>
    /// Component that stores item type information in a single int.
    /// Bit layout:
    /// - Bit 0: IsConsumable flag
    /// - Bit 1: IsWeapon flag
    /// - Bit 2: IsShield flag
    /// - Bits 3-31: Type value (shifted left by 3)
    /// </summary>
    public struct ItemComponent : IComponentData
    {
        public int ItemType;

        // Flags
        public bool IsConsumable => (ItemType & 1) != 0;
        public bool IsWeapon => (ItemType & 2) != 0;
        public bool IsShield => (ItemType & 4) != 0;

        // Type values (bits 3-31, shifted right by 3)
        public ConsumableType ConsumableType => (ConsumableType)((ItemType >> 3) & 0x1FFFFFFF);
        public WeaponType WeaponType => (WeaponType)((ItemType >> 3) & 0x1FFFFFFF);
        public ShieldType ShieldType => (ShieldType)((ItemType >> 3) & 0x1FFFFFFF);

        public static int Pack(bool isConsumable, bool isWeapon, bool isShield, int typeValue)
        {
            return (typeValue << 3) | (isShield ? 4 : 0) | (isWeapon ? 2 : 0) | (isConsumable ? 1 : 0);
        }
    }
}

