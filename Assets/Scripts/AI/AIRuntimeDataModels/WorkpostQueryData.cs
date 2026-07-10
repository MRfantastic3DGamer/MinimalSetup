using System.Runtime.InteropServices;
using Unity.Entities;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Filter parameters for <c>UtilityAIQueryType.Workpost</c>.
    /// Kept under 64 bytes so it can pack into <see cref="UtilityAIQuery.Packed"/>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct WorkpostQueryData
    {
        /// <summary>Type mask (flags). <c>WorkpostType.None</c> = any type.</summary>
        public WorkpostType TypeFilter;

        /// <summary>Variant to match. Negative values = any variant.</summary>
        public int VariantFilter;

        /// <summary>Minimum priority required for the workpost to be considered.</summary>
        public float MinPriority;

        /// <summary>Maximum search radius. Zero or negative means unlimited.</summary>
        public float MaxRange;

        /// <summary>If true, ignore workposts that already have an assignee.</summary>
        public byte UnassignedOnly;

        public bool MatchesVariant(int variant) => VariantFilter < 0 || VariantFilter == variant;
        public bool MatchesType(WorkpostType type) => TypeFilter == WorkpostType.None || (TypeFilter & type) != 0;
        public bool RequireUnassigned => UnassignedOnly != 0;
    }

    /// <summary>
    /// Result payload for a workpost query and for the
    /// <c>StatsType.AcquiredWorkpost</c> self-stats variant.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct WorkpostResultData
    {
        public Entity WorkPostEntity;
        public float3 Position;
        public float Distance;
        /// <summary>Stable id matching <see cref="AI.Schedule.SchedulePathNameHasher"/>.</summary>
        public uint PathNameHash;
        public int Variant;
        public float Priority;
        public WorkpostType Type;

        /// <summary>True when the result references a valid workpost entity.</summary>
        public bool HasWorkpost => WorkPostEntity != Entity.Null;

        public static WorkpostResultData None => new()
        {
            WorkPostEntity = Entity.Null,
            Position = float3.zero,
            Distance = float.MaxValue,
            PathNameHash = 0,
            Variant = 0,
            Priority = 0f,
            Type = WorkpostType.None,
        };
    }
}
