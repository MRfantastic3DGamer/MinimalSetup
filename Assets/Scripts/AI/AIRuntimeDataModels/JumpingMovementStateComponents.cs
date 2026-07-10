using Unity.Entities;
using Unity.Mathematics;

namespace Character.ModularStates
{
    public enum JumpingMovementPhase : byte
    {
        Aiming = 0,
        Windup = 1,
        InAir = 2,
        Landing = 3,
    }

    public struct JumpingMovementStateConfig : IComponentData
    {
        public float MovementInputThreshold;
        public float AimRotationSpeed;
        public float AimCompleteAngleDeg;
        public float MaxAimDuration;
        public float WindupDuration;
        public float JumpHorizontalImpulse;
        public float JumpVerticalImpulse;
        public float MinAirTime;
        public float LandingSettleDuration;
        public float AirGravityMultiplier;
    }

    public struct JumpingMovementStateVariables : IComponentData
    {
        public JumpingMovementPhase Phase;
        public float3 JumpDirection;
        public float TimeInPhase;
        public float TimeInAir;
        public byte LaunchApplied;
    }
}
