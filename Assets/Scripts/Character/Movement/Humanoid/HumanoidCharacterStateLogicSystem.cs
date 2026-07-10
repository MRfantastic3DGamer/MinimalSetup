using AgentActions.SystemGroups;
using AI.AIRuntimeDataModels;
using AI.LOD;
using Character.ModularStates;
using Character.Ragdoll;
using Unity.Burst;
using Unity.CharacterController;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;

namespace Character.Movement
{
    [BurstCompile]
    [UpdateInGroup(typeof(CharacterFixedStepSimulationSystemGroup))]
    public partial struct HumanoidCharacterStateLogicSystem : ISystem
    {
        ComponentLookup<IdleStateVariables> _idleVariablesLookup;
        ComponentLookup<GroundedStateVariables> _groundedVariablesLookup;
        ComponentLookup<JumpStateVariables> _jumpVariablesLookup;
        ComponentLookup<FallStateVariables> _fallVariablesLookup;
        ComponentLookup<CrouchStateVariables> _crouchVariablesLookup;
        ComponentLookup<LedgeClimbStateVariables> _ledgeClimbVariablesLookup;
        ComponentLookup<LadderClimbStateVariables> _ladderClimbVariablesLookup;
        ComponentLookup<RagdollStateVariables> _ragdollVariablesLookup;
        ComponentLookup<RagdollRuntimeState> _ragdollRuntimeLookup;
        ComponentLookup<RagdollingTag> _ragdollingTagLookup;
        ComponentLookup<ExternalCharacterForces> _externalForcesLookup;
        ComponentLookup<PhysicsCollider> _physicsColliderLookup;
        ComponentLookup<KinematicCharacterProperties> _characterPropertiesLookup;

        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            _idleVariablesLookup = state.GetComponentLookup<IdleStateVariables>(false);
            _groundedVariablesLookup = state.GetComponentLookup<GroundedStateVariables>(false);
            _jumpVariablesLookup = state.GetComponentLookup<JumpStateVariables>(false);
            _fallVariablesLookup = state.GetComponentLookup<FallStateVariables>(false);
            _crouchVariablesLookup = state.GetComponentLookup<CrouchStateVariables>(false);
            _ledgeClimbVariablesLookup = state.GetComponentLookup<LedgeClimbStateVariables>(false);
            _ladderClimbVariablesLookup = state.GetComponentLookup<LadderClimbStateVariables>(false);
            _ragdollVariablesLookup = state.GetComponentLookup<RagdollStateVariables>(false);
            _ragdollRuntimeLookup = state.GetComponentLookup<RagdollRuntimeState>(false);
            _ragdollingTagLookup = state.GetComponentLookup<RagdollingTag>(false);
            _externalForcesLookup = state.GetComponentLookup<ExternalCharacterForces>(true);
            _physicsColliderLookup = state.GetComponentLookup<PhysicsCollider>(true);
            _characterPropertiesLookup = state.GetComponentLookup<KinematicCharacterProperties>(false);
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            _idleVariablesLookup.Update(ref state);
            _groundedVariablesLookup.Update(ref state);
            _jumpVariablesLookup.Update(ref state);
            _fallVariablesLookup.Update(ref state);
            _crouchVariablesLookup.Update(ref state);
            _ledgeClimbVariablesLookup.Update(ref state);
            _ladderClimbVariablesLookup.Update(ref state);
            _ragdollVariablesLookup.Update(ref state);
            _ragdollRuntimeLookup.Update(ref state);
            _ragdollingTagLookup.Update(ref state);
            _externalForcesLookup.Update(ref state);
            _physicsColliderLookup.Update(ref state);
            _characterPropertiesLookup.Update(ref state);

            bool hasPhysicsWorld = SystemAPI.TryGetSingleton<PhysicsWorldSingleton>(out var physicsWorldSingleton);

            var job = new HumanoidCharacterStateLogicJob
            {
                DeltaTime = SystemAPI.Time.DeltaTime,
                HasPhysicsWorld = hasPhysicsWorld,
                PhysicsWorld = hasPhysicsWorld ? physicsWorldSingleton.PhysicsWorld : default,
                IdleVariablesLookup = _idleVariablesLookup,
                GroundedVariablesLookup = _groundedVariablesLookup,
                JumpVariablesLookup = _jumpVariablesLookup,
                FallVariablesLookup = _fallVariablesLookup,
                CrouchVariablesLookup = _crouchVariablesLookup,
                LedgeClimbVariablesLookup = _ledgeClimbVariablesLookup,
                LadderClimbVariablesLookup = _ladderClimbVariablesLookup,
                RagdollVariablesLookup = _ragdollVariablesLookup,
                RagdollRuntimeLookup = _ragdollRuntimeLookup,
                RagdollingTagLookup = _ragdollingTagLookup,
                ExternalForcesLookup = _externalForcesLookup,
                PhysicsColliderLookup = _physicsColliderLookup,
                CharacterPropertiesLookup = _characterPropertiesLookup,
            };

            state.Dependency = job.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        [WithAll(typeof(HumanoidMovementTag))]
        [WithNone(typeof(AgentSimplifiedMovement))]
        public partial struct HumanoidCharacterStateLogicJob : IJobEntity
        {
            public float DeltaTime;
            public bool HasPhysicsWorld;
            [ReadOnly] public PhysicsWorld PhysicsWorld;

            [NativeDisableParallelForRestriction] public ComponentLookup<IdleStateVariables> IdleVariablesLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<GroundedStateVariables> GroundedVariablesLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<JumpStateVariables> JumpVariablesLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<FallStateVariables> FallVariablesLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<CrouchStateVariables> CrouchVariablesLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<LedgeClimbStateVariables> LedgeClimbVariablesLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<LadderClimbStateVariables> LadderClimbVariablesLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<RagdollStateVariables> RagdollVariablesLookup;
            [ReadOnly] public ComponentLookup<RagdollRuntimeState> RagdollRuntimeLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<RagdollingTag> RagdollingTagLookup;
            [ReadOnly] public ComponentLookup<ExternalCharacterForces> ExternalForcesLookup;
            [ReadOnly] public ComponentLookup<PhysicsCollider> PhysicsColliderLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<KinematicCharacterProperties> CharacterPropertiesLookup;

            public void Execute(
                Entity entity,
                in CharacterDataBlobReference characterDataRef,
                ref CurrentStateComponent currentState,
                in CharacterInput input,
                ref KinematicCharacterBody body,
                ref LocalTransform localTransform)
            {
                ref CharacterMovementBlob movement = ref characterDataRef.Blob.Value.Movement;
                if (movement.SystemType != CharacterMovementSystemType.Humanoid)
                {
                    return;
                }

                ref HumanoidMovementBlob humanoidConfig = ref movement.Humanoid;

                var ctx = new HumanoidMovementExecutionContext
                {
                    DeltaTime = DeltaTime,
                    HasPhysicsWorld = HasPhysicsWorld,
                    PhysicsWorld = PhysicsWorld,
                    IdleVariablesLookup = IdleVariablesLookup,
                    GroundedVariablesLookup = GroundedVariablesLookup,
                    JumpVariablesLookup = JumpVariablesLookup,
                    FallVariablesLookup = FallVariablesLookup,
                    CrouchVariablesLookup = CrouchVariablesLookup,
                    LedgeClimbVariablesLookup = LedgeClimbVariablesLookup,
                    LadderClimbVariablesLookup = LadderClimbVariablesLookup,
                    RagdollVariablesLookup = RagdollVariablesLookup,
                    RagdollRuntimeLookup = RagdollRuntimeLookup,
                    RagdollingTagLookup = RagdollingTagLookup,
                    ExternalForcesLookup = ExternalForcesLookup,
                    PhysicsColliderLookup = PhysicsColliderLookup,
                    CharacterPropertiesLookup = CharacterPropertiesLookup,
                };

                HumanoidMovementLogic.Update(
                    entity,
                    ref humanoidConfig,
                    ref ctx,
                    ref currentState,
                    in input,
                    ref body,
                    ref localTransform);
            }
        }
    }
}
