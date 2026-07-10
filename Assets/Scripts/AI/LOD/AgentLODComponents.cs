using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace AI.LOD
{
    /// <summary>
    /// Per-agent LOD data driven by distance to the active camera.
    /// Tier 0 = near (full physics + every-frame brain),
    /// Tier 1 = mid  (full physics + reduced brain frequency),
    /// Tier 2 = far  (simplified movement + very infrequent brain).
    /// </summary>
    public struct AgentLOD : IComponentData
    {
        public float DistanceSqToCamera;
        public byte Tier;
        public int BrainUpdateInterval;
        public float GroundY;
    }

    /// <summary>
    /// Enableable tag. When enabled the entity uses cheap position-based movement
    /// instead of the full kinematic character controller pipeline.
    /// Physics/state-logic systems exclude entities where this is enabled;
    /// <see cref="SimplifiedMovementSystem"/> processes them instead.
    /// </summary>
    public struct AgentSimplifiedMovement : IComponentData, IEnableableComponent { }

    /// <summary>
    /// World singleton that controls LOD distance thresholds and brain-update cadences.
    /// Created automatically by <see cref="AgentLODSystem"/> if missing.
    /// </summary>
    public struct AgentLODSingleton : IComponentData
    {
        /// <summary>Squared distance below which agents are Tier 0 (near).</summary>
        public float NearDistanceSq;

        /// <summary>Squared distance above which agents are Tier 2 (far / simplified movement).</summary>
        public float FarDistanceSq;

        /// <summary>Brain update cadence (in frames) for Tier 0.</summary>
        public int NearBrainInterval;

        /// <summary>Brain update cadence (in frames) for Tier 1.</summary>
        public int MidBrainInterval;

        /// <summary>Brain update cadence (in frames) for Tier 2.</summary>
        public int FarBrainInterval;

        /// <summary>
        /// Current simulation frame counter, written each frame by <see cref="AgentLODSystem"/>
        /// so Burst-compiled brain systems can read it without touching UnityEngine.Time.
        /// </summary>
        public ulong FrameCount;

        public static AgentLODSingleton Default => new()
        {
            NearDistanceSq = 30f * 30f,
            FarDistanceSq = 60f * 60f,
            NearBrainInterval = 1,
            MidBrainInterval = 4,
            FarBrainInterval = 16,
            FrameCount = 0,
        };
    }

    /// <summary>
    /// Helper used by brain systems to decide whether an agent should run its
    /// sensor / belief / action-decision pipeline on a given frame.
    /// </summary>
    [BurstCompile]
    public static class AgentLODUtils
    {
        [BurstCompile]
        public static bool ShouldUpdateBrain(in AgentLOD lod, ulong frameCount, int entityIndex)
        {
            if (lod.BrainUpdateInterval <= 1) return true;
            var phase = entityIndex % lod.BrainUpdateInterval;
            return (frameCount % math.asulong(lod.BrainUpdateInterval)) == math.asulong(phase);
        }
    }
}
