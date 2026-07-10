using AI.AIRuntimeDataModels;
using Character.ModularStates;
using Character.Ragdoll;
using Unity.CharacterController;
using Unity.Mathematics;

namespace Character.Movement
{
    public static class HumanoidMovementDesignBake
    {
        public static HumanoidMovementBlob ToBlob(HumanoidMovementDesign design)
        {
            if (design == null)
            {
                design = new HumanoidMovementDesign();
            }

            var modularConfig = ModularCharacterComponent.GetDefault();
            modularConfig.Gravity = design.Gravity;
            modularConfig.RotationSharpness = design.RotationSharpness;
            modularConfig.WaistHeight = design.WaistHeight;
            modularConfig.ModelRootForward = math.normalizesafe(design.ModelRootForward, new float3(0f, 0f, 1f));
            modularConfig.ModelRootUp = math.normalizesafe(design.ModelRootUp, new float3(0f, 1f, 0f));
            modularConfig.LedgeCategory = design.LedgeCategory;
            modularConfig.ClimbableTag = design.ClimbableTag;
            modularConfig.StepAndSlopeHandling = design.StepAndSlopeHandling;

            return new HumanoidMovementBlob
            {
                ModularCharacterConfig = modularConfig,
                IdleConfig = new IdleStateConfig
                {
                    RotationSpeed = design.IdleRotationSpeed,
                    FidgetInterval = design.IdleFidgetInterval,
                },
                GroundedConfig = new GroundedStateConfig
                {
                    WalkSpeed = design.WalkSpeed,
                    RunSpeed = design.RunSpeed,
                    Acceleration = design.Acceleration,
                    Deceleration = design.Deceleration,
                    RotationSpeed = design.RotationSpeed,
                    CoyoteTime = design.CoyoteTime,
                    MaxLeanAngle = design.MaxLeanAngle,
                    LeanSpeed = design.LeanSpeed,
                },
                JumpConfig = new JumpStateConfig
                {
                    JumpImpulse = design.JumpImpulse,
                    JumpBufferTime = design.JumpBufferTime,
                    VariableJumpHeightFactor = design.VariableJumpHeightFactor,
                },
                FallConfig = new FallStateConfig
                {
                    MaxFallSpeed = design.MaxFallSpeed,
                    AirControl = design.AirControl,
                    GravityMultiplier = design.GravityMultiplier,
                },
                CrouchConfig = new CrouchStateConfig
                {
                    CrouchSpeed = design.CrouchSpeed,
                    CrouchHeight = design.CrouchHeight,
                    StandHeight = design.StandHeight,
                },
                LedgeClimbConfig = new LedgeClimbStateConfig
                {
                    LedgeForwardDistance = design.LedgeForwardDistance,
                    LedgeMinHeight = design.LedgeMinHeight,
                    LedgeMaxHeight = design.LedgeMaxHeight,
                    SurfaceProbingHeight = design.SurfaceProbingHeight,
                    LedgeSideProbingLength = design.LedgeSideProbingLength,
                    LedgeMoveSpeed = design.LedgeMoveSpeed,
                    LedgeRotationSharpness = design.LedgeRotationSharpness,
                    LedgeGrabBlockDuration = design.LedgeGrabBlockDuration,
                    ApproachDuration = design.ApproachDuration,
                    RiseDuration = design.RiseDuration,
                    StepForwardDuration = design.StepForwardDuration,
                    StandForwardOffset = design.StandForwardOffset,
                },
                LadderClimbConfig = new LadderClimbStateConfig
                {
                    DetectionDistance = design.LadderDetectionDistance,
                    ClimbingDistanceFromSurface = design.ClimbingDistanceFromSurface,
                    ClimbingSpeed = design.ClimbingSpeed,
                    ClimbingMovementSharpness = design.ClimbingMovementSharpness,
                    ClimbingRotationSharpness = design.ClimbingRotationSharpness,
                    TopExitForwardOffset = design.LadderTopExitForwardOffset,
                },
                RagdollConfig = new RagdollStateConfig
                {
                    RecoveryBlendDuration = design.RagdollRecoveryBlendDuration,
                    PelvisBoneIndex = 0,
                    HardLandingImpactSpeed = design.HardLandingImpactSpeed,
                },
            };
        }
    }
}
