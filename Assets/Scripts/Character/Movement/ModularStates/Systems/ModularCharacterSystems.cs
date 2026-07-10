using AgentActions.SystemGroups;
using AI.AIRuntimeDataModels;
using AI.LOD;
using Character.Ragdoll;
using Unity.Entities;
using Unity.Burst;
using Unity.Collections;
using Unity.Physics;
using Unity.CharacterController;
using Unity.Burst.Intrinsics;
using Unity.Transforms;

namespace Character.ModularStates
{
    [BurstCompile]
    [UpdateInGroup(typeof(KinematicCharacterPhysicsUpdateGroup))] // Run IN the character group
    public partial struct ModularCharacterPhysicsUpdateSystem : ISystem
    {
        EntityQuery _characterQuery;
        ModularCharacterUpdateContext _context;
        KinematicCharacterUpdateContext _baseContext;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            _characterQuery = KinematicCharacterUtilities.GetBaseCharacterQueryBuilder()
                .WithAll<CharacterDataBlobReference, CurrentStateComponent>()
                .WithNone<AgentSimplifiedMovement>()
                .Build(ref state);

            _context = new ModularCharacterUpdateContext();
            _context.OnSystemCreate(ref state);
            _baseContext = new KinematicCharacterUpdateContext();
            _baseContext.OnSystemCreate(ref state);
                
            state.RequireForUpdate(_characterQuery);
            state.RequireForUpdate<PhysicsWorldSingleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            _context.OnSystemUpdate(ref state);
            _baseContext.OnSystemUpdate(ref state, SystemAPI.Time, SystemAPI.GetSingleton<PhysicsWorldSingleton>());

            var ragdollingTagLookup = SystemAPI.GetComponentLookup<RagdollingTag>(true);
            ragdollingTagLookup.Update(ref state);

            var job = new ModularCharacterPhysicsUpdateJob
            {
                Context = _context,
                BaseContext = _baseContext,
                RagdollingTagLookup = ragdollingTagLookup,
            };

            state.Dependency = job.ScheduleParallel(_characterQuery, state.Dependency);
        }

        [BurstCompile]
        [WithAll(typeof(Simulate))]
        public partial struct ModularCharacterPhysicsUpdateJob : IJobEntity, IJobEntityChunkBeginEnd
        {
            public ModularCharacterUpdateContext Context;
            public KinematicCharacterUpdateContext BaseContext;
            [ReadOnly] public ComponentLookup<RagdollingTag> RagdollingTagLookup;

            private void Execute(
                Entity entity,
                RefRW<LocalTransform> localTransform,
                RefRW<KinematicCharacterProperties> characterProperties,
                RefRW<KinematicCharacterBody> characterBody,
                RefRW<PhysicsCollider> physicsCollider,
                in CharacterDataBlobReference characterDataReference,
                RefRW<CurrentStateComponent> currentState,
                DynamicBuffer<KinematicCharacterHit> characterHitsBuffer,
                DynamicBuffer<StatefulKinematicCharacterHit> statefulHitsBuffer,
                DynamicBuffer<KinematicCharacterDeferredImpulse> deferredImpulsesBuffer,
                DynamicBuffer<KinematicVelocityProjectionHit> velocityProjectionHits)
            {
                if (RagdollingTagLookup.HasComponent(entity) && RagdollingTagLookup.IsComponentEnabled(entity))
                {
                    return;
                }

                var characterProcessor = new ModularCharacterProcessor
                {
                    CharacterDataAccess = new KinematicCharacterDataAccess(
                        entity,
                        localTransform,
                        characterProperties,
                        characterBody,
                        physicsCollider,
                        characterHitsBuffer,
                        statefulHitsBuffer,
                        deferredImpulsesBuffer,
                        velocityProjectionHits
                    ),
                    CharacterDataReference = characterDataReference,
                    CurrentState = currentState
                };

                characterProcessor.PhysicsUpdate(ref Context, ref BaseContext);
            }

            public bool OnChunkBegin(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask,
                in v128 chunkEnabledMask)
            {
                BaseContext.EnsureCreationOfTmpCollections();
                return true;
            }

            public void OnChunkEnd(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask,
                in v128 chunkEnabledMask, bool chunkWasExecuted)
            {
            }
        }
    }
    
    [UpdateInGroup(typeof(PostFixedStepSimulationSystemGroup))]
    [BurstCompile]
    public partial struct ModularCharacterVariableUpdateSystem : ISystem
    {
        EntityQuery _characterQuery;
        ModularCharacterUpdateContext _context;
        KinematicCharacterUpdateContext _baseContext;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<PhysicsWorldSingleton>();
            _characterQuery = KinematicCharacterUtilities.GetBaseCharacterQueryBuilder()
                .WithAll<CharacterDataBlobReference, CurrentStateComponent>()
                .WithNone<AgentSimplifiedMovement>()
                .Build(ref state);

            _context = new ModularCharacterUpdateContext();
            _context.OnSystemCreate(ref state);
            _baseContext = new KinematicCharacterUpdateContext();
            _baseContext.OnSystemCreate(ref state);
                
            state.RequireForUpdate(_characterQuery);
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            _context.OnSystemUpdate(ref state);
            _baseContext.OnSystemUpdate(ref state, SystemAPI.Time, SystemAPI.GetSingleton<PhysicsWorldSingleton>());

            var job = new ModularCharacterVariableUpdateJob
            {
                Context = _context,
                BaseContext = _baseContext
            };

            job.ScheduleParallel(_characterQuery, state.Dependency).Complete();
        }

        [BurstCompile]
        [WithAll(typeof(Simulate))]
        public partial struct ModularCharacterVariableUpdateJob : IJobEntity, IJobEntityChunkBeginEnd
        {
            public ModularCharacterUpdateContext Context;
            public KinematicCharacterUpdateContext BaseContext;

            public void Execute(
                Entity entity,
                RefRW<LocalTransform> localTransform,
                RefRW<KinematicCharacterProperties> characterProperties,
                RefRW<KinematicCharacterBody> characterBody,
                RefRW<PhysicsCollider> physicsCollider,
                in CharacterDataBlobReference characterDataReference,
                RefRW<CurrentStateComponent> currentState,
                DynamicBuffer<KinematicCharacterHit> characterHitsBuffer,
                DynamicBuffer<StatefulKinematicCharacterHit> statefulHitsBuffer,
                DynamicBuffer<KinematicCharacterDeferredImpulse> deferredImpulsesBuffer,
                DynamicBuffer<KinematicVelocityProjectionHit> velocityProjectionHits)
            {
                var characterProcessor = new ModularCharacterProcessor
                {
                    CharacterDataAccess = new KinematicCharacterDataAccess(
                        entity,
                        localTransform,
                        characterProperties,
                        characterBody,
                        physicsCollider,
                        characterHitsBuffer,
                        statefulHitsBuffer,
                        deferredImpulsesBuffer,
                        velocityProjectionHits
                    ),
                    CharacterDataReference = characterDataReference,
                    CurrentState = currentState
                };

                characterProcessor.VariableUpdate(ref Context, ref BaseContext);

                // Slime state timers (TimeInPhase, TimeInAir, TimeIdle) are updated in
                // SlimeCharacterStateLogicSystem via SlimeMovementLogic.UpdateVariable.
            }

            public bool OnChunkBegin(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask,
                in v128 chunkEnabledMask)
            {
                BaseContext.EnsureCreationOfTmpCollections();
                return true;
            }

            public void OnChunkEnd(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask,
                in v128 chunkEnabledMask, bool chunkWasExecuted)
            {
            }
        }
    }
}
