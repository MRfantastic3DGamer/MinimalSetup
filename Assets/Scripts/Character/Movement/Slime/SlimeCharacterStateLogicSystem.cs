using AgentActions.SystemGroups;
using AI.AIRuntimeDataModels;
using AI.LOD;
using Character.ModularStates;
using Unity.Burst;
using Unity.Collections;
using Unity.CharacterController;
using Unity.Entities;
using Unity.Transforms;

namespace Character.Movement
{
    [BurstCompile]
    [UpdateInGroup(typeof(CharacterFixedStepSimulationSystemGroup))]
    public partial struct SlimeCharacterStateLogicSystem : ISystem
    {
        ComponentLookup<IdleStateVariables> _idleVariablesLookup;
        ComponentLookup<JumpingMovementStateVariables> _jumpingMovementVariablesLookup;
        ComponentLookup<ExternalCharacterForces> _externalForcesLookup;

        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            _idleVariablesLookup = state.GetComponentLookup<IdleStateVariables>(false);
            _jumpingMovementVariablesLookup = state.GetComponentLookup<JumpingMovementStateVariables>(false);
            _externalForcesLookup = state.GetComponentLookup<ExternalCharacterForces>(true);
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            _idleVariablesLookup.Update(ref state);
            _jumpingMovementVariablesLookup.Update(ref state);
            _externalForcesLookup.Update(ref state);

            var job = new SlimeCharacterStateLogicJob
            {
                DeltaTime = SystemAPI.Time.DeltaTime,
                IdleVariablesLookup = _idleVariablesLookup,
                JumpingMovementVariablesLookup = _jumpingMovementVariablesLookup,
                ExternalForcesLookup = _externalForcesLookup,
            };

            state.Dependency = job.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        [WithAll(typeof(SlimeMovementTag))]
        [WithNone(typeof(AgentSimplifiedMovement))]
        public partial struct SlimeCharacterStateLogicJob : IJobEntity
        {
            public float DeltaTime;

            [NativeDisableParallelForRestriction] public ComponentLookup<IdleStateVariables> IdleVariablesLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<JumpingMovementStateVariables> JumpingMovementVariablesLookup;
            [ReadOnly] public ComponentLookup<ExternalCharacterForces> ExternalForcesLookup;

            public void Execute(
                Entity entity,
                in CharacterDataBlobReference characterDataRef,
                ref CurrentStateComponent currentState,
                in CharacterInput input,
                ref KinematicCharacterBody body,
                ref LocalTransform localTransform)
            {
                ref CharacterMovementBlob movement = ref characterDataRef.Blob.Value.Movement;
                if (movement.SystemType != CharacterMovementSystemType.Slime)
                {
                    return;
                }

                ref SlimeMovementBlob slimeConfig = ref movement.Slime;

                var ctx = new SlimeMovementExecutionContext
                {
                    DeltaTime = DeltaTime,
                    IdleVariablesLookup = IdleVariablesLookup,
                    JumpingMovementVariablesLookup = JumpingMovementVariablesLookup,
                    ExternalForcesLookup = ExternalForcesLookup,
                };

                SlimeMovementLogic.Update(
                    entity,
                    ref slimeConfig,
                    ref ctx,
                    ref currentState,
                    in input,
                    ref body,
                    ref localTransform);
            }
        }
    }
}
