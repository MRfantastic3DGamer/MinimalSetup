using System;
using System.Runtime.InteropServices;
using Unity.Entities;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Categorises the behaviour associated with a workpost.
    /// Flags so queries can filter by multiple types at once (and future-proofs additional
    /// kinds such as Guard, Crafting, Socialise, Production...).
    /// </summary>
    [Flags]
    public enum WorkpostType : uint
    {
        None = 0,
        Patrol = 1 << 0,
    }

    /// <summary>
    /// Type-specific data bag for Patrol / Guard style workposts (path-following).
    /// Kept as its own struct so future workpost archetypes can carry different payloads.
    /// </summary>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct GuardWorkpostStats
    {
        /// <summary>Name hash referencing an entry in the baked <see cref="AI.Schedule.ScheduleBlob"/>.</summary>
        public uint PathNameHash;

        public static GuardWorkpostStats Default => new()
        {
            PathNameHash = 0
        };
    }

    /// <summary>
    /// Runtime component describing a workpost in the world.
    /// Acquired / released by character <see cref="WorkpostHolder"/>s via <c>FollowSchedule</c> (embedded
    /// <see cref="AI.GOAP.Actions.Actuator.Workpost.WorkpostUsage"/>), legacy <c>AcquireWorkpost</c>/<c>DropWorkpost</c> actuators,
    /// and <see cref="Systems.WorkpostCleanupSystem"/>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct Workpost : IComponentData
    {
        /// <summary>Which behaviour(s) this workpost advertises.</summary>
        public WorkpostType Type;

        /// <summary>Priority in [-1000, +1000]. Higher values are more desirable to claim.</summary>
        public float Priority;

        /// <summary>
        /// Integer tag to distinguish between otherwise identical workposts (e.g. different
        /// squads, different ideologies). Used by queries via <see cref="Data.WorkpostQueryData.VariantFilter"/>.
        /// </summary>
        public int Variant;

        /// <summary>Patrol / guard payload. Valid when <see cref="Type"/> has the <see cref="WorkpostType.Patrol"/> flag.</summary>
        public GuardWorkpostStats GuardStats;

        /// <summary>
        /// World-space position used for KD-tree indexing (built once by
        /// <see cref="Systems.WorkpostIndexSystem"/>).
        /// </summary>
        public float3 Position;

        /// <summary>Currently assigned character, or <see cref="Entity.Null"/> when free.</summary>
        public Entity Assignee;

        public bool IsFree => Assignee == Entity.Null;

        public static Workpost Default => new()
        {
            Type = WorkpostType.None,
            Priority = 0f,
            Variant = 0,
            GuardStats = GuardWorkpostStats.Default,
            Position = float3.zero,
            Assignee = Entity.Null
        };
    }
}
