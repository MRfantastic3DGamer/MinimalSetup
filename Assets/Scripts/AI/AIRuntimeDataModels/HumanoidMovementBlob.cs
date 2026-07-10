using AI.AIRuntimeDataModels;
using Character.ModularStates;
using Character.Ragdoll;

namespace Character.Movement
{
    public struct HumanoidMovementBlob
    {
        public ModularCharacterComponent ModularCharacterConfig;
        public IdleStateConfig IdleConfig;
        public GroundedStateConfig GroundedConfig;
        public JumpStateConfig JumpConfig;
        public FallStateConfig FallConfig;
        public CrouchStateConfig CrouchConfig;
        public LedgeClimbStateConfig LedgeClimbConfig;
        public LadderClimbStateConfig LadderClimbConfig;
        public RagdollStateConfig RagdollConfig;
    }
}
