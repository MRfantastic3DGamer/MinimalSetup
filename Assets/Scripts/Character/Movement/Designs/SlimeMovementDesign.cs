using System;
using Unity.CharacterController;
using Unity.Mathematics;

namespace Character.Movement
{
    [Serializable]
    public class SlimeMovementDesign
    {
        public AuthoringKinematicCharacterProperties CharacterProperties = AuthoringKinematicCharacterProperties.GetDefault();

        public float3 Gravity = new float3(0, -15f, 0);
        public float RotationSharpness = 10f;
        public float WaistHeight = 0.5f;

        public float3 ModelRootForward = new float3(0, 0, 1);
        public float3 ModelRootUp = new float3(0, 1, 0);

        public float3 InitialExternalForce;
        public float3 InitialExternalImpulse;

        public BasicStepAndSlopeHandlingParameters StepAndSlopeHandling = MakeDefaultStepAndSlope();

        public float IdleRotationSpeed = 360f;
        public float IdleFidgetInterval = 0f;

        public float MovementInputThreshold = 0.01f;
        public float AimRotationSpeed = 540f;
        public float AimCompleteAngleDeg = 10f;
        public float MaxAimDuration = 0.35f;
        public float WindupDuration = 0.12f;
        public float JumpHorizontalImpulse = 3f;
        public float JumpVerticalImpulse = 5f;
        public float MinAirTime = 0.08f;
        public float LandingSettleDuration = 0.15f;
        public float AirGravityMultiplier = 1f;

        static BasicStepAndSlopeHandlingParameters MakeDefaultStepAndSlope()
        {
            var p = BasicStepAndSlopeHandlingParameters.GetDefault();
            p.StepHandling = true;
            p.MaxStepHeight = 0.2f;
            return p;
        }
    }
}
