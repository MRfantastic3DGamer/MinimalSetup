using System;
using UnityEngine;

namespace AI.DataModels.Attributes
{
    /// <summary>
    /// Draws an int as a dropdown of action catalog ids from the active <see cref="ActionCatalogRegistry"/>.
    /// Optional <paramref name="categoryFilter"/> limits choices to entries with that category (OrdinalIgnoreCase).
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class ActionIdDropdownAttribute : PropertyAttribute
    {
        public ActionIdDropdownAttribute(string categoryFilter = null)
        {
            CategoryFilter = categoryFilter;
        }

        public string CategoryFilter { get; }
    }
}
