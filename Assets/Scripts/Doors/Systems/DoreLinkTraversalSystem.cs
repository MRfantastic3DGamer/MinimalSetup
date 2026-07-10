using AgentActions.SystemGroups;
using Character;
using ProjectDawn.Navigation;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Doors.Systems
{
    [BurstCompile]
    [UpdateInGroup(typeof(PreFixedStepSimulationSystemGroup))]
    [UpdateAfter(typeof(NavigationMotionBridgeSystem))]
    public partial struct DoorLinkTraversalSystem : ISystem
    {
        const float LinkTraversalCompleteDistanceSq = 0.01f;

        EntityQuery _doorQuery;

        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            _doorQuery = SystemAPI.QueryBuilder()
                .WithAll<Door, DoorLink>()
                .Build();

            state.RequireForUpdate<LinkTraversal>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            if (_doorQuery.IsEmpty)
            {
                return;
            }

            var doorEntities = _doorQuery.ToEntityArray(Allocator.TempJob);
            var doorLinks = _doorQuery.ToComponentDataArray<DoorLink>(Allocator.TempJob);
            var doorLookup = SystemAPI.GetComponentLookup<Door>(false);
            var linkTraversalLookup = SystemAPI.GetComponentLookup<LinkTraversal>(false);
            doorLookup.Update(ref state);
            linkTraversalLookup.Update(ref state);

            var job = new DoorLinkTraversalJob
            {
                DoorEntities = doorEntities,
                DoorLinks = doorLinks,
                DoorLookup = doorLookup,
                LinkTraversalLookup = linkTraversalLookup,
            };

            state.Dependency = job.ScheduleParallel(state.Dependency);
            state.Dependency = doorEntities.Dispose(state.Dependency);
            state.Dependency = doorLinks.Dispose(state.Dependency);
        }

        [BurstCompile]
        [WithAll(typeof(LinkTraversal))]
        public partial struct DoorLinkTraversalJob : IJobEntity
        {
            [ReadOnly] public NativeArray<Entity> DoorEntities;
            [ReadOnly] public NativeArray<DoorLink> DoorLinks;

            [NativeDisableParallelForRestriction]
            public ComponentLookup<Door> DoorLookup;

            [NativeDisableParallelForRestriction]
            public ComponentLookup<LinkTraversal> LinkTraversalLookup;

            void Execute(
                Entity entity,
                ref CharacterInput characterInput,
                in LocalTransform transform,
                in NavMeshLinkTraversal linkTraversal)
            {
                float3 endPoint = linkTraversal.Seek.End.GetClosestPortalPoint(transform.Position);
                float distanceSq = math.distancesq(endPoint, transform.Position);

                if (distanceSq < LinkTraversalCompleteDistanceSq)
                {
                    LinkTraversalLookup.SetComponentEnabled(entity, false);
                    return;
                }

                TryOpenMatchingDoor(linkTraversal, transform.Position);
                characterInput.Movement = math.normalizesafe(endPoint - transform.Position);
            }

            void TryOpenMatchingDoor(in NavMeshLinkTraversal linkTraversal, float3 agentPosition)
            {
                float3 startPoint = linkTraversal.Seek.Start.Left;
                float3 endPoint = linkTraversal.Seek.End.GetClosestPortalPoint(agentPosition);
                float3 linkMidpoint = (startPoint + endPoint) * 0.5f;

                float bestDistanceSq = float.MaxValue;
                Entity bestDoor = Entity.Null;

                for (int i = 0; i < DoorLinks.Length; i++)
                {
                    float distanceSq = math.distancesq(DoorLinks[i].Center, linkMidpoint);
                    if (distanceSq > DoorLinks[i].MatchRadiusSq || distanceSq >= bestDistanceSq)
                    {
                        continue;
                    }

                    bestDistanceSq = distanceSq;
                    bestDoor = DoorEntities[i];
                }

                if (bestDoor == Entity.Null || !DoorLookup.HasComponent(bestDoor))
                {
                    return;
                }

                var door = DoorLookup[bestDoor];
                door.OpenRequested = true;
                DoorLookup[bestDoor] = door;
            }
        }
    }
}
