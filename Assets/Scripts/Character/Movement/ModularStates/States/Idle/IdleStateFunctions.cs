using AI.AIRuntimeDataModels;
using Unity.Mathematics;
using Unity.CharacterController;
using Unity.Transforms;

namespace Character.ModularStates
{
    public static class IdleStateFunctions
    {
        public static void OnEnter(
            ref IdleStateVariables variables,
            ref CurrentStateComponent currentState,
            ref KinematicCharacterBody body
        )
        {
            variables.TimeIdle = 0f;
            // Zero out horizontal velocity
            body.RelativeVelocity.x = 0;
            body.RelativeVelocity.z = 0;
        }

        public static void OnExit(
            ref IdleStateVariables variables
        )
        {
        }

        public static void OnPhysicsUpdate(
            float deltaTime,
            in IdleStateConfig config,
            ref IdleStateVariables variables,
            in CharacterInput input,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform
        )
        {
            float3 intendedVelocity = body.RelativeVelocity;
            intendedVelocity.x = 0f;
            intendedVelocity.z = 0f;

            intendedVelocity += ExternalCharacterForcesUtilities.GetVelocityDelta(externalForces, deltaTime);
            body.RelativeVelocity = intendedVelocity;
            
            float3 lookDirection = new float3(input.LookDirection.x, 0f, input.LookDirection.z);
            if (math.lengthsq(lookDirection) > 0f)
            {
                float3 lookDirNormalized = math.normalizesafe(lookDirection);

                // Apply base rotation (facing)
                CharacterControlUtilities.SlerpRotationTowardsDirectionAroundUp(
                    ref localTransform.Rotation,
                    deltaTime,
                    lookDirNormalized,
                    MathUtilities.GetUpFromRotation(localTransform.Rotation),
                    config.RotationSpeed);
            }
        }

        public static void OnVariableUpdate(
            float deltaTime,
            ref IdleStateVariables variables
        )
        {
            variables.TimeIdle += deltaTime;
        }

        public static CharacterState EvaluateTransitions(
            in AvailableStatesComponent available,
            in IdleStateConfig config,
            in IdleStateVariables variables,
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

            if (available.HasGrounded && math.lengthsq(input.Movement.xz) > 0.01f)
                return CharacterState.Grounded;

            return CharacterState.Idle;
        }
    }
}
