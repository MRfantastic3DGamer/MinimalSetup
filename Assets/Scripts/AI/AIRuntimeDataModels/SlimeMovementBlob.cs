using AI.AIRuntimeDataModels;
using Character.ModularStates;

namespace Character.Movement
{
    public struct SlimeMovementBlob
    {
        public ModularCharacterComponent ModularCharacterConfig;
        public IdleStateConfig IdleConfig;
        public JumpingMovementStateConfig JumpingMovementConfig;
    }
}
