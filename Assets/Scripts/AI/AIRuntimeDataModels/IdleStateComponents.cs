using Unity.Entities;

namespace Character.ModularStates
{
    public struct IdleStateConfig : IComponentData
    {
        public float RotationSpeed;
        public float FidgetInterval;
    }

    public struct IdleStateVariables : IComponentData
    {
        public float TimeIdle;
    }
}
