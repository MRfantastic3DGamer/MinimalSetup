using AgentActions.AuthoringCatalogs;
using UnityEngine;

namespace GameData.Memory
{
    /// <summary>
    /// Marks an <see cref="int"/> as a memory type id drawn from a sibling <see cref="MemoryTypesConfigSO"/> reference.
    /// </summary>
    public sealed class MemoryTypeIdFromConfigAttribute : CatalogFromConfigAttribute
    {
        public string TypesConfigPath => ConfigPath;

        public MemoryTypeIdFromConfigAttribute(string typesConfigPath, bool allowNone = true)
            : base(typesConfigPath, allowNone)
        {
        }
    }
}
