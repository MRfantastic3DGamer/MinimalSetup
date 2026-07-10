using AI.AIRuntimeDataModels;
using Character.Ragdoll;
using Unity.Mathematics;
using Unity.CharacterController;

namespace Character.ModularStates
{
    public static class FallStateFunctions
    {
        public static void OnEnter(
            ref FallStateVariables variables,
            ref CurrentStateComponent currentState,
            ref KinematicCharacterBody body,
            ref LedgeClimbStateVariables ledgeVariables,
            ref LadderClimbStateVariables ladderVariables
        )
        {
            // Intercept Ledge Climb Exits
            if (currentState.PreviousState == CharacterState.LedgeClimb)
            {
                float3 up = math.normalizesafe(body.GroundingUp, new float3(0f, 1f, 0f));

                if (ledgeVariables.IsWallLeaping)
                {
                    body.RelativeVelocity = -ledgeVariables.Forward * 2f + up * 6f;
                    body.IsGrounded = false;
                }
                else if (ledgeVariables.IsDropping)
                {
                    body.RelativeVelocity = -up * 2f;
                    body.IsGrounded = false;
                }

                ledgeVariables.IsWallLeaping = false;
                ledgeVariables.IsDropping = false;
            }
            // Intercept Ladder Climb Exits
            else if (currentState.PreviousState == CharacterState.LadderClimb)
            {
                if (ladderVariables.IsJumpingOff)
                {
                    // Apply the backward leap from the ladder
                    body.RelativeVelocity = ladderVariables.JumpOffVelocity;
                    body.IsGrounded = false;
                    
                    ladderVariables.IsJumpingOff = false;
                }
            }

            // Standard Fall Setup
            variables.PeakHeight = body.RelativeVelocity.y;
            variables.MinVerticalVelocity = body.RelativeVelocity.y;
        }

        public static void OnExit(
            ref FallStateVariables variables
        )
        {
        }

        public static void OnPhysicsUpdate(
            float deltaTime,
            in FallStateConfig config,
            ref FallStateVariables variables,
            in CharacterInput input,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body
        )
        {
            // Air Control
            float2 moveInput = new float2(input.Movement.x, input.Movement.z);
            if (math.lengthsq(moveInput) > 1f)
                moveInput = math.normalize(moveInput);

            float2 currentVelocity = new float2(body.RelativeVelocity.x, body.RelativeVelocity.z);
            float2 targetVelocity = moveInput * config.MaxFallSpeed;

            // Very low acceleration in air
            float2 newVelocity = math.lerp(currentVelocity, targetVelocity, config.AirControl * deltaTime);
            float3 intendedVelocity = body.RelativeVelocity;
            intendedVelocity.x = newVelocity.x;
            intendedVelocity.z = newVelocity.y;

            // Extra Gravity
            if (config.GravityMultiplier != 1f)
            {
                 // Standard gravity is applied by KinematicCharacterSystem usually. 
                 // If we want *extra*, we add it. 
                 // Assuming standard gravity is around -9.81 or similar.
                 intendedVelocity.y += -9.81f * (config.GravityMultiplier - 1f) * deltaTime;
            }

            intendedVelocity += ExternalCharacterForcesUtilities.GetVelocityDelta(externalForces, deltaTime);
            body.RelativeVelocity = intendedVelocity;

            if (intendedVelocity.y > variables.PeakHeight)
                variables.PeakHeight = intendedVelocity.y;

            if (intendedVelocity.y < variables.MinVerticalVelocity)
                variables.MinVerticalVelocity = intendedVelocity.y;
        }

        public static void OnVariableUpdate(
            float deltaTime,
            ref FallStateVariables variables
        )
        {
            // Update things
        }

        public static CharacterState EvaluateTransitions(
            in AvailableStatesComponent available,
            in FallStateConfig config,
            in FallStateVariables variables,
            in CharacterInput input,
            in CurrentStateComponent currentState,
            in KinematicCharacterBody body,
            in GroundedStateConfig groundedConfig,
            in RagdollStateConfig ragdollConfig
        )
        {
            if (body.IsGrounded && body.RelativeVelocity.y <= 0.1f)
            {
                float impactSpeed = -variables.MinVerticalVelocity;
                if (available.HasRagdolling &&
                    ragdollConfig.HardLandingImpactSpeed > 0f &&
                    impactSpeed >= ragdollConfig.HardLandingImpactSpeed)
                {
                    return CharacterState.Ragdolling;
                }

                return CharacterState.Grounded;
            }

            if (available.HasJump && (input.Jump || currentState.JumpBufferTimer > 0))
            {
                if (currentState.PreviousState == CharacterState.Grounded && 
                    currentState.TimeInState < groundedConfig.CoyoteTime)
                {
                    return CharacterState.Jump;
                }
            }

            return CharacterState.Fall;
        }
    }
}