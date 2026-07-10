using UnityEngine;

namespace Item
{
    /// <summary>
    /// Marks a <see cref="byte"/> as a bone type id resolved from <see cref="CharacterBoneTypesConfig"/>.
    /// </summary>
    public sealed class BoneTypeIdAttribute : PropertyAttribute
    {
        public bool AllowNone { get; }

        public BoneTypeIdAttribute(bool allowNone = false)
        {
            AllowNone = allowNone;
        }
    }
}
