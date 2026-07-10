using UnityEngine;

namespace GameData.Animation
{
    /// <summary>
    /// Marks an <see cref="int"/> as an armature type id resolved from <see cref="ArmatureTypesConfig"/>.
    /// </summary>
    public class ArmatureTypeIdAttribute : PropertyAttribute
    {
        public bool AllowNone { get; }

        public ArmatureTypeIdAttribute(bool allowNone = true)
        {
            AllowNone = allowNone;
        }
    }
}
