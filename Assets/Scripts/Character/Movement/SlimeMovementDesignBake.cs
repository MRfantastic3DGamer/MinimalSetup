using AI.AIRuntimeDataModels;
using Character.ModularStates;
using Unity.Mathematics;

namespace Character.Movement
{
    public static class SlimeMovementDesignBake
    {
        public static SlimeMovementBlob ToBlob(SlimeMovementDesign design)
        {
            if (design == null)
            {
                design = new SlimeMovementDesign();
            }

            var modularConfig = ModularCharacterComponent.GetDefault();
            modularConfig.Gravity = design.Gravity;
            modularConfig.RotationSharpness = design.RotationSharpness;
            modularConfig.WaistHeight = design.WaistHeight;
            modularConfig.ModelRootForward = math.normalizesafe(design.ModelRootForward, new float3(0f, 0f, 1f));
            modularConfig.ModelRootUp = math.normalizesafe(design.ModelRootUp, new float3(0f, 1f, 0f));
            modularConfig.StepAndSlopeHandling = design.StepAndSlopeHandling;

            return new SlimeMovementBlob
            {
                ModularCharacterConfig = modularConfig,
                IdleConfig = new IdleStateConfig
                {
                    RotationSpeed = design.IdleRotationSpeed,
                    FidgetInterval = design.IdleFidgetInterval,
                },
                JumpingMovementConfig = new JumpingMovementStateConfig
                {
                    MovementInputThreshold = design.MovementInputThreshold,
                    AimRotationSpeed = design.AimRotationSpeed,
                    AimCompleteAngleDeg = design.AimCompleteAngleDeg,
                    MaxAimDuration = design.MaxAimDuration,
                    WindupDuration = design.WindupDuration,
                    JumpHorizontalImpulse = design.JumpHorizontalImpulse,
                    JumpVerticalImpulse = design.JumpVerticalImpulse,
                    MinAirTime = design.MinAirTime,
                    LandingSettleDuration = design.LandingSettleDuration,
                    AirGravityMultiplier = design.AirGravityMultiplier,
                },
            };
        }
    }
}
