using Unity.CharacterController;
using Unity.Mathematics;
using Unity.Physics.Authoring;

namespace Character.Movement
{
    /// <summary>
    /// Demo humanoid movement tuning baked by <see cref="HumanoidMovementDesignAuthoring"/>.
    /// Values are constant for demo purposes (not exposed in the Inspector).
    /// Source: Agent Actions/Assets/Imports/characters/servers_manager.prefab
    /// </summary>
    public static class HumanoidMovementDesignDemoDefaults
    {
        public const bool BakeModularStates = true;

        public static HumanoidMovementDesign Create()
        {
            var design = new HumanoidMovementDesign
            {
                CharacterProperties = CreateCharacterProperties(),
                Gravity = new float3(0f, -15f, 0f),
                RotationSharpness = 10f,
                WaistHeight = 1f,
                LedgeCategory = new PhysicsCategoryTags { Category30 = true },
                ClimbableTag = CustomPhysicsBodyTags.Nothing,
                ModelRootForward = new float3(0f, 0f, 1f),
                ModelRootUp = new float3(0f, 1f, 0f),
                InitialExternalForce = float3.zero,
                InitialExternalImpulse = float3.zero,
                StepAndSlopeHandling = CreateStepAndSlopeHandling(),
                IdleRotationSpeed = 360f,
                IdleFidgetInterval = 5f,
                WalkSpeed = 5f,
                RunSpeed = 10f,
                Acceleration = 10f,
                Deceleration = 10f,
                RotationSpeed = 360f,
                CoyoteTime = 0.2f,
                MaxLeanAngle = 30f,
                LeanSpeed = 10f,
                JumpImpulse = 10f,
                JumpBufferTime = 0.2f,
                VariableJumpHeightFactor = 0.5f,
                MaxFallSpeed = 20f,
                AirControl = 2f,
                GravityMultiplier = 1f,
                CrouchSpeed = 2.5f,
                CrouchHeight = 1f,
                StandHeight = 2f,
                LedgeForwardDistance = 0.6f,
                LedgeMinHeight = 0.8f,
                LedgeMaxHeight = 1.6f,
                SurfaceProbingHeight = 2f,
                LedgeSideProbingLength = 0.35f,
                LedgeMoveSpeed = 1.5f,
                LedgeRotationSharpness = 12f,
                LedgeGrabBlockDuration = 0.3f,
                ApproachDuration = 0.25f,
                RiseDuration = 0.35f,
                StepForwardDuration = 0.25f,
                StandForwardOffset = 0.4f,
                LadderDetectionDistance = 0.75f,
                ClimbingDistanceFromSurface = 0.2f,
                ClimbingSpeed = 3.5f,
                ClimbingMovementSharpness = 15f,
                ClimbingRotationSharpness = 12f,
                LadderTopExitForwardOffset = 0.45f,
                RagdollRecoveryBlendDuration = 0.5f,
                HardLandingImpactSpeed = 12f,
            };

            return design;
        }

        static AuthoringKinematicCharacterProperties CreateCharacterProperties()
        {
            var properties = AuthoringKinematicCharacterProperties.GetDefault();
            properties.CustomPhysicsBodyTags = CustomPhysicsBodyTags.Nothing;
            properties.InterpolatePosition = true;
            properties.InterpolateRotation = false;
            properties.EvaluateGrounding = true;
            properties.SnapToGround = true;
            properties.GroundSnappingDistance = 0.5f;
            properties.EnhancedGroundPrecision = false;
            properties.MaxGroundedSlopeAngle = 60f;
            properties.DetectMovementCollisions = true;
            properties.DecollideFromOverlaps = true;
            properties.ProjectVelocityOnInitialOverlaps = false;
            properties.MaxContinuousCollisionsIterations = 8;
            properties.MaxOverlapDecollisionIterations = 2;
            properties.DiscardMovementWhenExceedMaxIterations = true;
            properties.KillVelocityWhenExceedMaxIterations = true;
            properties.DetectObstructionsForParentBodyMovement = false;
            properties.SimulateDynamicBody = true;
            properties.Mass = 1f;
            return properties;
        }

        static BasicStepAndSlopeHandlingParameters CreateStepAndSlopeHandling()
        {
            var parameters = BasicStepAndSlopeHandlingParameters.GetDefault();
            parameters.StepHandling = true;
            parameters.MaxStepHeight = 0.3f;
            parameters.ExtraStepChecksDistance = 0.1f;
            parameters.CharacterWidthForStepGroundingCheck = 1f;
            parameters.PreventGroundingWhenMovingTowardsNoGrounding = true;
            parameters.HasMaxDownwardSlopeChangeAngle = false;
            parameters.MaxDownwardSlopeChangeAngle = 90f;
            parameters.ConstrainVelocityToGroundPlane = true;
            return parameters;
        }
    }
}
