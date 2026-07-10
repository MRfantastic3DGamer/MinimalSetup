using UnityEngine;

namespace GameData.SocialZones
{
    /// <summary>
    /// Marks an <see cref="int"/> as a social zone bit index. Drawn from <see cref="SocialZonesConfig"/>.
    /// </summary>
    public class SocialZoneIdAttribute : PropertyAttribute
    {
        public bool AllowNone { get; }
        public string ZonesConfigPath { get; }

        public SocialZoneIdAttribute(bool allowNone = true, string zonesConfigPath = null)
        {
            AllowNone = allowNone;
            ZonesConfigPath = zonesConfigPath;
        }
    }

    /// <summary>
    /// Social zone bit index from a <see cref="SocialZonesConfig"/> on the same serialized root.
    /// </summary>
    public sealed class SocialZoneIdFromConfigAttribute : SocialZoneIdAttribute
    {
        public SocialZoneIdFromConfigAttribute(string zonesConfigPath, bool allowNone = true)
            : base(allowNone, zonesConfigPath)
        {
        }
    }

    /// <summary>
    /// Marks a <see cref="uint"/> as a multi-select social zone bitmask.
    /// </summary>
    public class SocialZoneMaskAttribute : PropertyAttribute
    {
        public string ZonesConfigPath { get; }

        public SocialZoneMaskAttribute(string zonesConfigPath = null)
        {
            ZonesConfigPath = zonesConfigPath;
        }
    }
}
