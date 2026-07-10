using UnityEngine;

namespace GameData.Characters
{
    /// <summary>
    /// Marks an <see cref="int"/> as a faction id resolved from <see cref="FactionsConfig"/>.
    /// </summary>
    public class FactionIdAttribute : PropertyAttribute
    {
        public bool AllowNone { get; }

        public FactionIdAttribute(bool allowNone = true)
        {
            AllowNone = allowNone;
        }
    }
}
