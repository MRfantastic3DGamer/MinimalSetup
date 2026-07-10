using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Character.CharacterDesign
{
    /// <summary>
    /// Shared Newtonsoft settings for character design documents. Unity.Mathematics structs
    /// (float2/3/4, float4x4, quaternion, ...) expose swizzle properties (e.g. float3.xxxx returns a
    /// float4), which make Newtonsoft recurse forever and throw "Self referencing loop detected".
    /// This resolver serializes those structs by their backing fields only (x/y/z/w, c0..c3).
    /// The exporter and loader must use the same settings so the round-trip stays symmetric.
    /// </summary>
    public static class CharacterDesignJsonSettings
    {
        public static JsonSerializerSettings Create() => new()
        {
            ContractResolver = UnityMathematicsContractResolver.Instance,
        };

        private sealed class UnityMathematicsContractResolver : DefaultContractResolver
        {
            public static readonly UnityMathematicsContractResolver Instance = new();

            protected override List<MemberInfo> GetSerializableMembers(Type objectType)
            {
                if (objectType?.Namespace == "Unity.Mathematics")
                {
                    var members = new List<MemberInfo>();
                    foreach (FieldInfo field in objectType.GetFields(BindingFlags.Public | BindingFlags.Instance))
                    {
                        members.Add(field);
                    }

                    return members;
                }

                return base.GetSerializableMembers(objectType);
            }
        }
    }
}
