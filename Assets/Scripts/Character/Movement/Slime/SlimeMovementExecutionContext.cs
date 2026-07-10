using Character.ModularStates;
using Unity.Entities;

namespace Character.Movement
{
    public struct SlimeMovementExecutionContext
    {
        public float DeltaTime;
        public JumpingMovementPhase JumpingMovementEnterPhase;

        public ComponentLookup<IdleStateVariables> IdleVariablesLookup;
        public ComponentLookup<JumpingMovementStateVariables> JumpingMovementVariablesLookup;
        public ComponentLookup<ExternalCharacterForces> ExternalForcesLookup;
    }
}
