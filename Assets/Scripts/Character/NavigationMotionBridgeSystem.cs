using AgentActions.SystemGroups;
using Character.Navigation;
using ProjectDawn.Navigation;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace Character
{
    /// <summary>
    /// Bridges Project Dawn navigation (AgentBody) output to character locomotion input.
    /// </summary>
    [UpdateInGroup(typeof(PreFixedStepSimulationSystemGroup))]
    [BurstCompile]
    public partial struct NavigationMotionBridgeSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<AgentBody>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var controlledJob = new NavToInputControlledJob();
            state.Dependency = controlledJob.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }

        [BurstCompile]
        [WithAll(typeof(NavigationInputBridgeComponent))]
        public partial struct NavToInputControlledJob : IJobEntity
        {
            private void Execute(
                ref CharacterInput characterInputs,
                in AgentBody body,
                in NavigationInputBridgeComponent bridge)
            {
                if (!bridge.IsEnabled)
                {
                    return;
                }

                if (body.IsStopped)
                {
                    characterInputs.Movement = float3.zero;
                    return;
                }

                float forceMagnitude = math.length(body.Force);

                if (forceMagnitude < bridge.MinForceThreshold)
                {
                    characterInputs.Movement = float3.zero;
                    return;
                }

                float3 moveVector;
                if (bridge.NormalizeOutput)
                {
                    moveVector = math.normalize(body.Force);
                }
                else
                {
                    moveVector = math.normalize(body.Force) * math.min(forceMagnitude, 1f);
                }

                characterInputs.Movement = moveVector * bridge.SpeedMultiplier;
            }
        }
    }
}
