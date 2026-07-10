using Unity.Entities;
using Unity.Physics.Systems;

namespace AgentActions.SystemGroups
{
    /// <summary>
    /// Character input and state logic before kinematic character physics. Ordered before
    /// <see cref="PhysicsSystemGroup"/> (a valid sibling inside <see cref="FixedStepSimulationSystemGroup"/>);
    /// that transitively runs it before <c>KinematicCharacterPhysicsUpdateGroup</c>, which is nested inside
    /// the physics group and therefore cannot be targeted directly.
    /// </summary>
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    [UpdateBefore(typeof(PhysicsSystemGroup))]
    public partial class CharacterFixedStepSimulationSystemGroup : ComponentSystemGroup
    {
    }
}
