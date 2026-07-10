using UnityEngine;

namespace AgentActions.AuthoringCatalogs
{
    /// <summary>
    /// Base for catalog ids resolved from a sibling <see cref="ScriptableObject"/> reference on the same asset.
    /// </summary>
    public abstract class CatalogFromConfigAttribute : PropertyAttribute
    {
        public string ConfigPath { get; }
        public bool AllowNone { get; }

        protected CatalogFromConfigAttribute(string configPath, bool allowNone = true)
        {
            ConfigPath = configPath;
            AllowNone = allowNone;
        }
    }
}
