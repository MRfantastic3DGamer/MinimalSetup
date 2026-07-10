using Unity.Entities;

namespace Character.ModularStates
{
    public struct GroundedStateConfig : IComponentData
    {
        public float WalkSpeed;
        public float RunSpeed;
        public float Acceleration;
        public float Deceleration;
        public float RotationSpeed;
        public float CoyoteTime;
        public float MaxLeanAngle;
        public float LeanSpeed;
    }

    public struct GroundedStateVariables : IComponentData
    {
        public float CurrentSpeed;
        public float TimeSinceGrounded;
        public bool IsRunning;
        public float CurrentLean;
    }
}
