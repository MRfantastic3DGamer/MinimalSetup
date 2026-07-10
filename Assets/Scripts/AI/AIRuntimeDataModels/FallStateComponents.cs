using Unity.Entities;

namespace Character.ModularStates
{
    public struct FallStateConfig : IComponentData
    {
        public float MaxFallSpeed;
        public float AirControl;
        public float GravityMultiplier;
    }

    public struct FallStateVariables : IComponentData
    {
        public float PeakHeight;
        public float MinVerticalVelocity;
    }
}
