using AgentActions.SystemGroups;
using Character;
using ProjectDawn.Navigation;
using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

namespace Character.Navigation
{
    /// <summary>
    /// Applies baked <see cref="NavigationTargetComponent"/> destinations to <see cref="AgentBody"/>
    /// on the same ECS entity used by locomotion and <see cref="NavigationMotionBridgeSystem"/>.
    /// </summary>
    [UpdateInGroup(typeof(PreFixedStepSimulationSystemGroup))]
    [UpdateBefore(typeof(NavigationMotionBridgeSystem))]
    [BurstCompile]
    public partial struct NavigationDestinationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<NavigationTargetComponent>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var localTransformLookup = SystemAPI.GetComponentLookup<LocalTransform>(true);
            localTransformLookup.Update(ref state);

            foreach (var (body, target, entity) in
                     SystemAPI.Query<RefRW<AgentBody>, RefRO<NavigationTargetComponent>>()
                         .WithEntityAccess())
            {
                var targetData = target.ValueRO;
                if (targetData.TargetEntity == Entity.Null)
                {
                    continue;
                }

                if (!localTransformLookup.HasComponent(targetData.TargetEntity))
                {
                    continue;
                }

                body.ValueRW.SetDestination(localTransformLookup[targetData.TargetEntity].Position);

                if (!targetData.TrackMovingTarget)
                {
                    SystemAPI.SetComponentEnabled<NavigationTargetComponent>(entity, false);
                }
            }
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }
    }
}
