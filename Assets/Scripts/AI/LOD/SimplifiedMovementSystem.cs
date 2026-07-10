using AgentActions.SystemGroups;
using Character;
using Unity.Burst;
using Unity.CharacterController;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace AI.LOD
{
    /// <summary>
    /// Cheap movement for entities whose <see cref="AgentSimplifiedMovement"/> is enabled
    /// (LOD tier 2 – far from camera).  Reads <see cref="CharacterInput.Movement"/> written
    /// by the actuator / navigation bridge and translates the entity directly, pinned to the
    /// cached <see cref="AgentLOD.GroundY"/>.  No collision detection, no physics solver.
    ///
    /// Runs in FixedStepSimulationSystemGroup BEFORE the kinematic character group so that,
    /// when an agent transitions back to full physics, its position is already reasonable.
    /// </summary>
    [BurstCompile]
    [UpdateInGroup(typeof(CharacterFixedStepSimulationSystemGroup))]
    public partial struct SimplifiedMovementSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<AgentLODSingleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float dt = SystemAPI.Time.DeltaTime;
            state.Dependency = new SimplifiedMoveJob { DeltaTime = dt }.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        [WithAll(typeof(AgentSimplifiedMovement))]
        partial struct SimplifiedMoveJob : IJobEntity
        {
            public float DeltaTime;

            void Execute(
                ref LocalTransform transform,
                ref KinematicCharacterBody characterBody,
                in CharacterInput input,
                in AgentLOD lod,
                in CharacterDataBlobReference blobRef)
            {
                float speed = blobRef.Blob.Value.Movement.Humanoid.GroundedConfig.RunSpeed;
                float3 move = input.Movement;
                float moveMag = math.length(move);
                if (moveMag < 0.01f)
                {
                    characterBody.RelativeVelocity = float3.zero;
                    return;
                }

                float3 direction = move / moveMag;
                float clampedMag = math.min(moveMag, 1f);
                float3 displacement = direction * (clampedMag * speed * DeltaTime);

                float3 newPos = transform.Position + displacement;
                newPos.y = lod.GroundY;
                transform.Position = newPos;

                characterBody.RelativeVelocity = direction * (clampedMag * speed);

                if (math.lengthsq(direction) > 0.001f)
                {
                    float3 flatDir = math.normalizesafe(new float3(direction.x, 0f, direction.z));
                    if (math.lengthsq(flatDir) > 0.001f)
                    {
                        quaternion target = quaternion.LookRotationSafe(flatDir, math.up());
                        float rotSharpness = blobRef.Blob.Value.Movement.Humanoid.ModularCharacterConfig.RotationSharpness;
                        transform.Rotation = math.slerp(transform.Rotation, target, math.saturate(rotSharpness * DeltaTime));
                    }
                }
            }
        }
    }
}
