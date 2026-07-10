using System;
using Unity.CharacterController;
using Unity.Mathematics;
using Unity.Physics.Authoring;

namespace Character.Movement
{
    [Serializable]
    public class HumanoidMovementDesign
    {
        public AuthoringKinematicCharacterProperties CharacterProperties = AuthoringKinematicCharacterProperties.GetDefault();

        public float3 Gravity = new float3(0, -15f, 0);
        public float RotationSharpness = 10f;
        public float WaistHeight = 1f;
        public PhysicsCategoryTags LedgeCategory = new PhysicsCategoryTags { Category30 = true };
        public CustomPhysicsBodyTags ClimbableTag = CustomPhysicsBodyTags.Nothing;

        public float3 ModelRootForward = new float3(0, 0, 1);
        public float3 ModelRootUp = new float3(0, 1, 0);

        public float3 InitialExternalForce;
        public float3 InitialExternalImpulse;

        public BasicStepAndSlopeHandlingParameters StepAndSlopeHandling = MakeDefaultStepAndSlope();

        public float IdleRotationSpeed = 360f;
        public float IdleFidgetInterval = 5f;

        public float WalkSpeed = 5f;
        public float RunSpeed = 10f;
        public float Acceleration = 10f;
        public float Deceleration = 10f;
        public float RotationSpeed = 360f;
        public float CoyoteTime = 0.2f;
        public float MaxLeanAngle = 30f;
        public float LeanSpeed = 10f;

        public float JumpImpulse = 10f;
        public float JumpBufferTime = 0.2f;
        public float VariableJumpHeightFactor = 0.5f;

        public float MaxFallSpeed = 20f;
        public float AirControl = 2f;
        public float GravityMultiplier = 1f;

        public float CrouchSpeed = 2.5f;
        public float CrouchHeight = 1f;
        public float StandHeight = 2f;

        public float LedgeForwardDistance = 0.6f;
        public float LedgeMinHeight = 0.8f;
        public float LedgeMaxHeight = 1.6f;
        public float SurfaceProbingHeight = 2f;
        public float LedgeSideProbingLength = 0.35f;
        public float LedgeMoveSpeed = 1.5f;
        public float LedgeRotationSharpness = 12f;
        public float LedgeGrabBlockDuration = 0.3f;
        public float ApproachDuration = 0.25f;
        public float RiseDuration = 0.35f;
        public float StepForwardDuration = 0.25f;
        public float StandForwardOffset = 0.4f;

        public float LadderDetectionDistance = 0.75f;
        public float ClimbingDistanceFromSurface = 0.2f;
        public float ClimbingSpeed = 3.5f;
        public float ClimbingMovementSharpness = 15f;
        public float ClimbingRotationSharpness = 12f;
        public float LadderTopExitForwardOffset = 0.45f;

        public float RagdollRecoveryBlendDuration = 0.5f;
        public float HardLandingImpactSpeed = 12f;

        static BasicStepAndSlopeHandlingParameters MakeDefaultStepAndSlope()
        {
            var p = BasicStepAndSlopeHandlingParameters.GetDefault();
            p.StepHandling = true;
            p.MaxStepHeight = 0.3f;
            return p;
        }
    }
}
