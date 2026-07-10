using UnityEngine;

namespace Item
{
    /// <summary>
    /// Marks a <see cref="uint"/> as an item type id resolved from <see cref="ItemTypesConfig"/>.
    /// </summary>
    public sealed class ItemTypeIdAttribute : PropertyAttribute
    {
        public bool AllowAny { get; }

        public ItemTypeIdAttribute(bool allowAny = true)
        {
            AllowAny = allowAny;
        }
    }
}
