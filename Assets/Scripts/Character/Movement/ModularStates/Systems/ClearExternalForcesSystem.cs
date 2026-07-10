using AgentActions.SystemGroups;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace Character.ModularStates
{
    [BurstCompile]
    [UpdateInGroup(typeof(SimulationSystemGroup), OrderLast = true)]
    [UpdateAfter(typeof(CharacterBridgeSimulationSystemGroup))]
    public partial struct ClearExternalForcesSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<ExternalCharacterForces>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var job = new ClearExternalForcesJob();
            state.Dependency = job.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        private partial struct ClearExternalForcesJob : IJobEntity
        {
            public void Execute(ref ExternalCharacterForces forces)
            {
                forces.TotalForce = float3.zero;
                forces.TotalImpulse = float3.zero;
            }
        }
    }
}
