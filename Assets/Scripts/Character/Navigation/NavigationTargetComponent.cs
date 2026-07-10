using Unity.Entities;

namespace Character.Navigation
{
    /// <summary>
    /// Baked destination target for <see cref="NavigationDestinationSystem"/>.
    /// Resolves <see cref="TargetEntity"/> position into <see cref="ProjectDawn.Navigation.AgentBody.Destination"/>.
    /// </summary>
    public struct NavigationTargetComponent : IComponentData, IEnableableComponent
    {
        public Entity TargetEntity;
        public bool TrackMovingTarget;
    }
}
