using UnityEngine;

namespace GameData.Animation
{
    /// <summary>
    /// Marks an <see cref="int"/> as an animation type id. Drawn as a popup of names from <see cref="AnimationTypesConfig"/>.
    /// </summary>
    public class AnimationTypeIdAttribute : PropertyAttribute
    {
        public bool AllowNone { get; }
        public string TypesConfigPath { get; }
        public string FactionIdPath { get; }

        public AnimationTypeIdAttribute(bool allowNone = true, string typesConfigPath = null, string factionIdPath = null)
        {
            AllowNone = allowNone;
            TypesConfigPath = typesConfigPath;
            FactionIdPath = factionIdPath;
        }
    }

    /// <summary>
    /// Animation type id drawn from an <see cref="AnimationTypesConfig"/> reference on the same asset.
    /// </summary>
    public sealed class AnimationTypeIdFromConfigAttribute : AnimationTypeIdAttribute
    {
        public AnimationTypeIdFromConfigAttribute(string typesConfigPath, bool allowNone = true)
            : base(allowNone, typesConfigPath, factionIdPath: null)
        {
        }
    }
}
