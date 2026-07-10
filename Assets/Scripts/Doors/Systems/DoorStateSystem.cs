using AgentActions.SystemGroups;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

namespace Doors.Systems
{
    [BurstCompile]
    [UpdateInGroup(typeof(CharacterFixedStepSimulationSystemGroup))]
    public partial struct DoorStateSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Door>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float deltaTime = SystemAPI.Time.DeltaTime;

            var doorStateJob = new DoorStateJob
            {
                DeltaTime = deltaTime,
            };
            state.Dependency = doorStateJob.ScheduleParallel(state.Dependency);

            var hingeJob = new DoorHingeRotationJob
            {
                DoorLookup = SystemAPI.GetComponentLookup<Door>(true),
            };
            hingeJob.DoorLookup.Update(ref state);
            state.Dependency = hingeJob.ScheduleParallel(state.Dependency);

            var colliderJob = new DoorHingeColliderJob
            {
                DoorLookup = SystemAPI.GetComponentLookup<Door>(true),
            };
            colliderJob.DoorLookup.Update(ref state);
            state.Dependency = colliderJob.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        public partial struct DoorStateJob : IJobEntity
        {
            public float DeltaTime;

            void Execute(ref Door door)
            {
                if (door.OpenRequested)
                {
                    door.TargetOpen = true;
                    door.TimeSinceLastUse = 0f;
                }

                if (door.TargetOpen)
                {
                    door.OpenAmount = math.min(1f, door.OpenAmount + door.OpenSpeed * DeltaTime);
                    door.TimeSinceLastUse += DeltaTime;
                    if (door.TimeSinceLastUse >= door.AutoCloseDelay)
                    {
                        door.TargetOpen = false;
                        door.TimeSinceLastUse = 0f;
                    }
                }
                else
                {
                    door.OpenAmount = math.max(0f, door.OpenAmount - door.CloseSpeed * DeltaTime);
                }

                door.OpenRequested = false;
            }
        }

        [BurstCompile]
        public partial struct DoorHingeRotationJob : IJobEntity
        {
            [ReadOnly] public ComponentLookup<Door> DoorLookup;

            void Execute(in DoorHinge hinge, ref LocalTransform localTransform)
            {
                if (!DoorLookup.HasComponent(hinge.Door))
                {
                    return;
                }

                float openAmount = DoorLookup[hinge.Door].OpenAmount;
                localTransform.Rotation = math.slerp(hinge.ClosedRot, hinge.OpenRot, openAmount);
            }
        }

        [BurstCompile]
        public partial struct DoorHingeColliderJob : IJobEntity
        {
            public const float SettledEpsilon = 0.01f;

            [ReadOnly] public ComponentLookup<Door> DoorLookup;

            void Execute(
                in DoorHinge hinge,
                ref DoorHingeColliderState colliderState,
                ref PhysicsCollider physicsCollider)
            {
                if (!DoorLookup.HasComponent(hinge.Door) || !physicsCollider.Value.IsCreated)
                {
                    return;
                }

                float openAmount = DoorLookup[hinge.Door].OpenAmount;
                bool isAnimating = openAmount > SettledEpsilon && openAmount < 1f - SettledEpsilon;

                if (isAnimating)
                {
                    if (colliderState.IsSuppressed == 0)
                    {
                        colliderState.RestoredFilter = physicsCollider.Value.Value.GetCollisionFilter();
                        var filter = colliderState.RestoredFilter;
                        filter.CollidesWith = 0;
                        physicsCollider.Value.Value.SetCollisionFilter(filter);
                        colliderState.IsSuppressed = 1;
                    }
                }
                else if (colliderState.IsSuppressed != 0)
                {
                    physicsCollider.Value.Value.SetCollisionFilter(colliderState.RestoredFilter);
                    colliderState.IsSuppressed = 0;
                }
            }
        }
    }
}
