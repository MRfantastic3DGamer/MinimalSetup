using Unity.Entities;
using Unity.Transforms;

namespace AgentActions.SystemGroups
{
    /// <summary>
    /// Early simulation work that must finish before the fixed-step band (AI, spatial indexes, actuators).
    /// <see cref="FixedStepSimulationSystemGroup"/> is <c>OrderFirst</c> inside
    /// <see cref="SimulationSystemGroup"/>, so this group is also <c>OrderFirst</c>; only then can a sibling
    /// <see cref="UpdateBeforeAttribute"/> against the fixed-step group be honored instead of ignored.
    /// </summary>
    [UpdateInGroup(typeof(SimulationSystemGroup), OrderFirst = true)]
    [UpdateBefore(typeof(FixedStepSimulationSystemGroup))]
    public partial class PreFixedStepSimulationSystemGroup : ComponentSystemGroup
    {
    }

    /// <summary>
    /// Utility AI decision chain: sensors populate query results, beliefs are scored, GOAP plans actions.
    /// </summary>
    [UpdateInGroup(typeof(PreFixedStepSimulationSystemGroup))]
    public partial class AIDecisionPipelineSystemGroup : ComponentSystemGroup
    {
    }

    /// <summary>
    /// Kinematic character variable-step updates after fixed simulation completes.
    /// </summary>
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(FixedStepSimulationSystemGroup))]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial class PostFixedStepSimulationSystemGroup : ComponentSystemGroup
    {
    }

    /// <summary>
    /// Gameplay that consumes physics results (combat, destruction). Runs after the fixed-step band
    /// (which contains <c>PhysicsSystemGroup</c>) by ordering after <see cref="PostFixedStepSimulationSystemGroup"/>,
    /// a valid sibling inside <see cref="SimulationSystemGroup"/>. A direct <c>UpdateAfter(PhysicsSystemGroup)</c>
    /// is invalid here because that group lives nested inside the fixed-step group, not as a sibling.
    /// </summary>
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(PostFixedStepSimulationSystemGroup))]
    public partial class PostPhysicsSimulationSystemGroup : ComponentSystemGroup
    {
    }

    /// <summary>
    /// Hybrid bridge tick (playable graph, IK, procedural). Runs in simulation after the fixed-step band.
    /// Note: a Simulation group cannot run after the Presentation-band
    /// <see cref="CharacterAnimationPresentationSystemGroup"/> in the same frame (Presentation always
    /// follows Simulation), so it consumes the companions/poses produced by the previous frame's
    /// animation sync. That cross-band edge is therefore intentionally not expressed as an attribute.
    /// </summary>
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(PostFixedStepSimulationSystemGroup))]
    public partial class CharacterBridgeSimulationSystemGroup : ComponentSystemGroup
    {
    }
}
