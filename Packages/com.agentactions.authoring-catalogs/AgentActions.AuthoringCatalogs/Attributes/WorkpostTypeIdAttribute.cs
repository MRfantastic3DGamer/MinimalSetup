using UnityEngine;

namespace GameData.Workpost
{
    /// <summary>
    /// Marks an <see cref="int"/> as a work type bit index. Drawn from <see cref="WorkTypesConfig"/>.
    /// </summary>
    public class WorkpostTypeIdAttribute : PropertyAttribute
    {
        public bool AllowNone { get; }
        public string TypesConfigPath { get; }

        public WorkpostTypeIdAttribute(bool allowNone = true, string typesConfigPath = null)
        {
            AllowNone = allowNone;
            TypesConfigPath = typesConfigPath;
        }
    }

    /// <summary>
    /// Work type bit index from a <see cref="WorkTypesConfig"/> on the same serialized root.
    /// </summary>
    public sealed class WorkpostTypeIdFromConfigAttribute : WorkpostTypeIdAttribute
    {
        public WorkpostTypeIdFromConfigAttribute(string typesConfigPath, bool allowNone = true)
            : base(allowNone, typesConfigPath)
        {
        }
    }
}
