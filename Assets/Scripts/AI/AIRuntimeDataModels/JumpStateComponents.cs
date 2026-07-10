using Unity.Entities;

namespace Character.ModularStates
{
    public struct JumpStateConfig : IComponentData
    {
        public float JumpImpulse;
        public float JumpBufferTime;
        public float VariableJumpHeightFactor;
    }

    public struct JumpStateVariables : IComponentData
    {
        public float TimeSinceJumpPressed;
        public bool JumpRequestBuffered;
    }
}
