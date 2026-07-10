using AI.AIRuntimeDataModels;
using Unity.CharacterController;
using Unity.Mathematics;
using Unity.Transforms;

namespace Character.ModularStates
{
    public static class JumpingMovementStateFunctions
    {
        public static void OnEnter(
            ref JumpingMovementStateVariables variables,
            in CharacterInput input,
            in JumpingMovementStateConfig config,
            ref KinematicCharacterBody body,
            in LocalTransform localTransform,
            JumpingMovementPhase initialPhase)
        {
            variables.TimeInPhase = 0f;
            variables.TimeInAir = 0f;
            variables.LaunchApplied = 0;
            variables.Phase = initialPhase;

            if (initialPhase == JumpingMovementPhase.InAir)
            {
                variables.JumpDirection = ResolveJumpDirection(input, localTransform);
                return;
            }

            variables.JumpDirection = ResolveJumpDirection(input, localTransform);
            body.RelativeVelocity.x = 0f;
            body.RelativeVelocity.z = 0f;
        }

        public static void OnExit(ref JumpingMovementStateVariables variables)
        {
            variables.LaunchApplied = 0;
        }

        public static void OnPhysicsUpdate(
            float deltaTime,
            in JumpingMovementStateConfig config,
            in ModularCharacterComponent modularConfig,
            ref JumpingMovementStateVariables variables,
            in CharacterInput input,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform)
        {
            switch (variables.Phase)
            {
                case JumpingMovementPhase.Aiming:
                    UpdateAiming(deltaTime, config, ref variables, input, externalForces, ref body, ref localTransform);
                    break;

                case JumpingMovementPhase.Windup:
                    UpdateWindup(deltaTime, config, ref variables, externalForces, ref body, ref localTransform);
                    break;

                case JumpingMovementPhase.InAir:
                    UpdateInAir(deltaTime, config, modularConfig, ref variables, externalForces, ref body);
                    break;

                case JumpingMovementPhase.Landing:
                    UpdateLanding(deltaTime, config, ref variables, externalForces, ref body);
                    break;
            }
        }

        public static void OnVariableUpdate(float deltaTime, ref JumpingMovementStateVariables variables)
        {
            variables.TimeInPhase += deltaTime;

            if (variables.Phase == JumpingMovementPhase.InAir)
            {
                variables.TimeInAir += deltaTime;
            }
        }

        public static CharacterState EvaluateTransitions(
            in JumpingMovementStateConfig config,
            in JumpingMovementStateVariables variables,
            in KinematicCharacterBody body)
        {
            if (variables.Phase == JumpingMovementPhase.Landing &&
                variables.TimeInPhase >= config.LandingSettleDuration)
            {
                return CharacterState.Idle;
            }

            return CharacterState.JumpingMovement;
        }

        static void UpdateAiming(
            float deltaTime,
            in JumpingMovementStateConfig config,
            ref JumpingMovementStateVariables variables,
            in CharacterInput input,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform)
        {
            body.RelativeVelocity.x = 0f;
            body.RelativeVelocity.z = 0f;
            body.RelativeVelocity += ExternalCharacterForcesUtilities.GetVelocityDelta(externalForces, deltaTime);

            variables.JumpDirection = ResolveJumpDirection(input, localTransform);
            RotateTowardsJumpDirection(deltaTime, config.AimRotationSpeed, variables.JumpDirection, ref localTransform);

            if (ShouldLaunch(config, variables, localTransform))
            {
                if (config.WindupDuration > 0f)
                {
                    variables.Phase = JumpingMovementPhase.Windup;
                    variables.TimeInPhase = 0f;
                }
                else
                {
                    ApplyLaunch(config, ref variables, ref body);
                }
            }
        }

        static void UpdateWindup(
            float deltaTime,
            in JumpingMovementStateConfig config,
            ref JumpingMovementStateVariables variables,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform)
        {
            body.RelativeVelocity.x = 0f;
            body.RelativeVelocity.z = 0f;
            body.RelativeVelocity += ExternalCharacterForcesUtilities.GetVelocityDelta(externalForces, deltaTime);
            RotateTowardsJumpDirection(deltaTime, config.AimRotationSpeed, variables.JumpDirection, ref localTransform);

            if (variables.TimeInPhase >= config.WindupDuration)
            {
                ApplyLaunch(config, ref variables, ref body);
            }
        }

        static void UpdateInAir(
            float deltaTime,
            in JumpingMovementStateConfig config,
            in ModularCharacterComponent modularConfig,
            ref JumpingMovementStateVariables variables,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body)
        {
            float3 gravity = modularConfig.Gravity;
            if (config.AirGravityMultiplier != 1f)
            {
                gravity *= config.AirGravityMultiplier;
            }

            CharacterControlUtilities.AccelerateVelocity(ref body.RelativeVelocity, gravity, deltaTime);
            body.RelativeVelocity += ExternalCharacterForcesUtilities.GetVelocityDelta(externalForces, deltaTime);

            if (body.IsGrounded && variables.TimeInAir >= config.MinAirTime)
            {
                variables.Phase = JumpingMovementPhase.Landing;
                variables.TimeInPhase = 0f;
                body.RelativeVelocity.x = 0f;
                body.RelativeVelocity.z = 0f;
            }
        }

        static void UpdateLanding(
            float deltaTime,
            in JumpingMovementStateConfig config,
            ref JumpingMovementStateVariables variables,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body)
        {
            body.RelativeVelocity.x = 0f;
            body.RelativeVelocity.z = 0f;
            body.RelativeVelocity += ExternalCharacterForcesUtilities.GetVelocityDelta(externalForces, deltaTime);
        }

        static bool ShouldLaunch(
            in JumpingMovementStateConfig config,
            in JumpingMovementStateVariables variables,
            in LocalTransform localTransform)
        {
            if (variables.TimeInPhase >= config.MaxAimDuration)
            {
                return true;
            }

            float3 forward = math.normalizesafe(
                new float3(MathUtilities.GetForwardFromRotation(localTransform.Rotation).x, 0f,
                    MathUtilities.GetForwardFromRotation(localTransform.Rotation).z),
                new float3(0f, 0f, 1f));

            float cosLimit = math.cos(math.radians(config.AimCompleteAngleDeg));
            return math.dot(forward, variables.JumpDirection) >= cosLimit;
        }

        static void ApplyLaunch(
            in JumpingMovementStateConfig config,
            ref JumpingMovementStateVariables variables,
            ref KinematicCharacterBody body)
        {
            body.IsGrounded = false;
            body.RelativeVelocity = variables.JumpDirection * config.JumpHorizontalImpulse +
                                    new float3(0f, config.JumpVerticalImpulse, 0f);
            variables.Phase = JumpingMovementPhase.InAir;
            variables.TimeInPhase = 0f;
            variables.TimeInAir = 0f;
            variables.LaunchApplied = 1;
        }

        static void RotateTowardsJumpDirection(
            float deltaTime,
            float aimRotationSpeed,
            float3 jumpDirection,
            ref LocalTransform localTransform)
        {
            CharacterControlUtilities.SlerpRotationTowardsDirectionAroundUp(
                ref localTransform.Rotation,
                deltaTime,
                jumpDirection,
                MathUtilities.GetUpFromRotation(localTransform.Rotation),
                aimRotationSpeed);
        }

        static float3 ResolveJumpDirection(in CharacterInput input, in LocalTransform localTransform)
        {
            float3 move = new float3(input.Movement.x, 0f, input.Movement.z);
            if (math.lengthsq(move) > 0.0001f)
            {
                return math.normalize(move);
            }

            float3 forward = MathUtilities.GetForwardFromRotation(localTransform.Rotation);
            forward.y = 0f;
            return math.normalizesafe(forward, new float3(0f, 0f, 1f));
        }
    }
}
