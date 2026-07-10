using Unity.Entities;

namespace AgentActions.SystemGroups
{
    /// <summary>
    /// Root presentation band for character companions, equipment, and dependent UI.
    /// </summary>
    [UpdateInGroup(typeof(PresentationSystemGroup))]
    public partial class CharacterPresentationSystemGroup : ComponentSystemGroup
    {
    }

    /// <summary>
    /// Spawns companions, applies frame-perfect ECS transform sync, plays animation clips.
    /// The whole Presentation band already runs after Simulation (including
    /// <c>PostFixedStepSimulationSystemGroup</c>), so no explicit cross-band ordering attribute is needed.
    /// </summary>
    [UpdateInGroup(typeof(CharacterPresentationSystemGroup))]
    public partial class CharacterAnimationPresentationSystemGroup : ComponentSystemGroup
    {
    }

    /// <summary>
    /// Equipment visuals follow presentation bones. Ordered after
    /// <see cref="CharacterAnimationPresentationSystemGroup"/> (a valid sibling) so companions and bone
    /// poses exist first; the simulation-band bridge tick already ran earlier in the frame.
    /// </summary>
    [UpdateInGroup(typeof(CharacterPresentationSystemGroup))]
    [UpdateAfter(typeof(CharacterAnimationPresentationSystemGroup))]
    public partial class CharacterEquipmentPresentationSystemGroup : ComponentSystemGroup
    {
    }

    /// <summary>
    /// Cinemachine and other camera rigs that follow presentation roots.
    /// </summary>
    [UpdateInGroup(typeof(PresentationSystemGroup))]
    [UpdateAfter(typeof(CharacterPresentationSystemGroup))]
    public partial class CameraPresentationSystemGroup : ComponentSystemGroup
    {
    }

    /// <summary>
    /// World-space UI ferries that depend on spawned presentation companions.
    /// </summary>
    [UpdateInGroup(typeof(PresentationSystemGroup))]
    [UpdateAfter(typeof(CharacterPresentationSystemGroup))]
    public partial class CharacterUIPresentationSystemGroup : ComponentSystemGroup
    {
    }

    /// <summary>
    /// Baked mechanism child transform playback (doors, elevators, etc.).
    /// </summary>
    [UpdateInGroup(typeof(PresentationSystemGroup))]
    public partial class WorldMechanismPresentationSystemGroup : ComponentSystemGroup
    {
    }
}
