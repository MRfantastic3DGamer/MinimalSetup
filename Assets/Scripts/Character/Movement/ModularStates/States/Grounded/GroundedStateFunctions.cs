using AI.AIRuntimeDataModels;
using Unity.Mathematics;
using Unity.CharacterController;
using Unity.Transforms;

namespace Character.ModularStates
{
    public static class GroundedStateFunctions
    {
        public static void OnEnter(
            ref GroundedStateVariables variables,
            ref CurrentStateComponent currentState,
            ref KinematicCharacterBody body
        )
        {
            variables.TimeSinceGrounded = 0f;
            variables.CurrentSpeed = math.length(new float2(body.RelativeVelocity.x, body.RelativeVelocity.z));
            variables.IsRunning = false;
            variables.CurrentLean = 0f; // Reset lean on enter
        }

        public static void OnExit(
            ref GroundedStateVariables variables
        )
        {
        }

        public static void OnPhysicsUpdate(
            float deltaTime,
            in GroundedStateConfig config,
            ref GroundedStateVariables variables,
            in CharacterInput input,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform
        )
        {
            // 1. Handle Movement Input
            float2 moveInput = new float2(input.Movement.x, input.Movement.z);
            if (math.lengthsq(moveInput) > 1f)
                moveInput = math.normalize(moveInput);

            float targetSpeed = input.Sprint ? config.RunSpeed : config.WalkSpeed;
            variables.IsRunning = input.Sprint;
            
            float2 targetVelocity = moveInput * targetSpeed;
            float2 currentVelocity = new float2(body.RelativeVelocity.x, body.RelativeVelocity.z);

            // 2. Apply Acceleration
            float2 newVelocity = math.lerp(currentVelocity, targetVelocity, config.Acceleration * deltaTime);
            float3 intendedVelocity = body.RelativeVelocity;
            intendedVelocity.x = newVelocity.x;
            intendedVelocity.z = newVelocity.y;

            float groundedForceFriction = body.IsGrounded ? config.Deceleration : 0f;
            intendedVelocity += ExternalCharacterForcesUtilities.GetVelocityDelta(externalForces, deltaTime, groundedForceFriction);
            body.RelativeVelocity = intendedVelocity;

            // 3. Handle Rotation
            float3 lookDirection = new float3(input.LookDirection.x, 0f, input.LookDirection.z);
            if (math.lengthsq(lookDirection) > 0f)
            {
                float3 lookDirNormalized = math.normalizesafe(lookDirection);
                // float3 currentForward = MathUtilities.GetForwardFromRotation(localTransform.Rotation);

                // Calculate lean for procedural animation (stored in variables, applied to waist)
                // float speed = math.length(newVelocity);
                // float speedFactor = math.clamp(speed / config.RunSpeed, 0f, 1f);
                // float3 cross = math.cross(currentForward, lookDirNormalized);
                // float turnAmount = math.dot(cross, MathUtilities.GetUpFromRotation(localTransform.Rotation));
                // float targetLean = turnAmount * speedFactor * config.MaxLeanAngle;
                // variables.CurrentLean = math.lerp(variables.CurrentLean, targetLean, config.LeanSpeed * deltaTime);

                // Apply base rotation (facing)
                CharacterControlUtilities.SlerpRotationTowardsDirectionAroundUp(
                    ref localTransform.Rotation,
                    deltaTime,
                    lookDirNormalized,
                    MathUtilities.GetUpFromRotation(localTransform.Rotation),
                    config.RotationSpeed);
            }
            else
            {
                // If not moving/looking, slowly reset lean to 0
                // variables.CurrentLean = math.lerp(variables.CurrentLean, 0f, config.LeanSpeed * deltaTime);
            }
        }

        public static void OnVariableUpdate(
            float deltaTime,
            ref GroundedStateVariables variables
        )
        {
            variables.TimeSinceGrounded += deltaTime;
        }

        // ... EvaluateTransitions remains the same ...
        public static CharacterState EvaluateTransitions(
            in AvailableStatesComponent available,
            in GroundedStateConfig config,
            in GroundedStateVariables variables,
            in CharacterInput input,
            in CurrentStateComponent currentState,
            in KinematicCharacterBody body
        )
        {
            if (!body.IsGrounded && available.HasFall)
                return CharacterState.Fall;

            if (available.HasJump && (input.Jump || currentState.JumpBufferTimer > 0))
                return CharacterState.Jump;

            if (available.HasCrouch && input.Crouch)
                return CharacterState.Crouch;

            if (math.lengthsq(new float2(input.Movement.x, input.Movement.z)) < 0.01f && available.HasIdle)
                return CharacterState.Idle;

            return CharacterState.Grounded;
        }

        public static void UpdateProceduralAnimation(
            in GroundedStateVariables variables,
            in ModularCharacterComponent modularChar,
            ref ProceduralAnimationComponent procData
        )
        {
            // 1. Calculate the "Stand Up" correction
            // Project the current forward onto the horizontal plane
            float3 horizontalForward = math.forward();
            //     math.normalizesafe(new float3(
            //     modularChar.ModelRootForward.x, 
            //     0f, 
            //     modularChar.ModelRootForward.z
            // ));
    
            // Fallback if pointing straight up/down
            // if (math.lengthsq(horizontalForward) < 0.001f)
            // {
            //     horizontalForward = new float3(0, 0, 1);
            // }
    
            // This rotation points the character in their current horizontal direction, standing upright
            quaternion standUpRotation = quaternion.LookRotationSafe(horizontalForward, new float3(0, 1, 0));

            // 2. Calculate the Tilt Rotation around the horizontal forward
            float tiltAngle = variables.CurrentLean;
            quaternion tiltRotation = quaternion.AxisAngle(horizontalForward, -tiltAngle);

            // 3. Combine them into character tilt
            procData.characterTilt = math.mul(standUpRotation, tiltRotation);
            procData.characterTiltWeight = 1f;
        }
    }
}