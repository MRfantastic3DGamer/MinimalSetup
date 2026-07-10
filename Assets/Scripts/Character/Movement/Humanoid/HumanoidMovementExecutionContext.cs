using Character.ModularStates;
using Character.Ragdoll;
using Unity.CharacterController;
using Unity.Entities;
using Unity.Physics;

namespace Character.Movement
{
    public struct HumanoidMovementExecutionContext
    {
        public float DeltaTime;
        public bool HasPhysicsWorld;
        public PhysicsWorld PhysicsWorld;

        public ComponentLookup<IdleStateVariables> IdleVariablesLookup;
        public ComponentLookup<GroundedStateVariables> GroundedVariablesLookup;
        public ComponentLookup<JumpStateVariables> JumpVariablesLookup;
        public ComponentLookup<FallStateVariables> FallVariablesLookup;
        public ComponentLookup<CrouchStateVariables> CrouchVariablesLookup;
        public ComponentLookup<LedgeClimbStateVariables> LedgeClimbVariablesLookup;
        public ComponentLookup<LadderClimbStateVariables> LadderClimbVariablesLookup;
        public ComponentLookup<RagdollStateVariables> RagdollVariablesLookup;
        public ComponentLookup<RagdollRuntimeState> RagdollRuntimeLookup;
        public ComponentLookup<RagdollingTag> RagdollingTagLookup;
        public ComponentLookup<ExternalCharacterForces> ExternalForcesLookup;
        public ComponentLookup<PhysicsCollider> PhysicsColliderLookup;
        public ComponentLookup<KinematicCharacterProperties> CharacterPropertiesLookup;
    }
}
