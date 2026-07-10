using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using Unity.Entities;

namespace AI.Workpost
{
    /// <summary>
    /// Component granting a character the ability to own a workpost.
    /// Baked onto characters via <c>CharacterData.ProvideWorkpostHolder</c>.
    ///
    /// <c>FollowSchedule</c> (via embedded <c>WorkpostUsage</c>) and legacy <c>AcquireWorkpost</c> / <c>DropWorkpost</c>
    /// actuators update <see cref="CurrentWorkpost"/> and the target <see cref="Workpost.Assignee"/>; a later
    /// <see cref="Systems.WorkpostCleanupSystem"/> run reconciles any races (two agents claiming the same workpost,
    /// or one side out of sync).
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct WorkpostHolder : IComponentData
    {
        /// <summary>Currently assigned workpost (<see cref="Entity.Null"/> when none).</summary>
        public Entity CurrentWorkpost;

        public bool HasWorkpost => CurrentWorkpost != Entity.Null;

        public static WorkpostHolder Empty => new()
        {
            CurrentWorkpost = Entity.Null,
        };
    }
}
