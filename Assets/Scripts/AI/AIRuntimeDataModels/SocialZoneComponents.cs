using Unity.Entities;

namespace AI.SocialStealth
{
    /// <summary>Baked on social zone trigger volumes; <see cref="ZoneMask"/> is a single bit (1 &lt;&lt; zone id).</summary>
    public struct SocialZone : IComponentData
    {
        public uint ZoneMask;
    }

    /// <summary>Current social zones occupied by a character (bitmask, updated on trigger enter/exit).</summary>
    public struct SocialZoneOccupancy : IComponentData
    {
        public uint Zones;
    }
}
