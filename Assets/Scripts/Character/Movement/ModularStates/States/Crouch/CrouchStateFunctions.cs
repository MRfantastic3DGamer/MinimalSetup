using AI.AIRuntimeDataModels;
using Unity.Mathematics;
using Unity.CharacterController;

namespace Character.ModularStates
{
    public static class CrouchStateFunctions
    {
        public static void OnEnter(
            ref CrouchStateVariables variables,
            ref CurrentStateComponent currentState,
            ref KinematicCharacterBody body
        )
        {
            variables.CurrentCrouchAmount = 1f;
        }

        public static void OnExit(
            ref CrouchStateVariables variables
        )
        {
        }

        public static void OnPhysicsUpdate(
            float deltaTime,
            in CrouchStateConfig config,
            ref CrouchStateVariables variables,
            in CharacterInput input,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body
        )
        {
            float2 moveInput = new float2(input.Movement.x, input.Movement.z);
            if (math.lengthsq(moveInput) > 1f)
                moveInput = math.normalize(moveInput);

            float targetSpeed = config.CrouchSpeed;
            float2 targetVelocity = moveInput * targetSpeed;
            float2 currentVelocity = new float2(body.RelativeVelocity.x, body.RelativeVelocity.z);

            // Immediate or fast lerp for responsiveness
            float2 newVelocity = math.lerp(currentVelocity, targetVelocity, 10f * deltaTime);

            float3 intendedVelocity = body.RelativeVelocity;
            intendedVelocity.x = newVelocity.x;
            intendedVelocity.z = newVelocity.y;

            intendedVelocity += ExternalCharacterForcesUtilities.GetVelocityDelta(externalForces, deltaTime);
            body.RelativeVelocity = intendedVelocity;
        }

        public static void OnVariableUpdate(
            float deltaTime,
            ref CrouchStateVariables variables
        )
        {
        }

        public static CharacterState EvaluateTransitions(
            in AvailableStatesComponent available,
            in CrouchStateConfig config,
            in CrouchStateVariables variables,
            in CharacterInput input,
            in CurrentStateComponent currentState,
            in KinematicCharacterBody body
        )
        {
            if (!body.IsGrounded && available.HasFall)
                return CharacterState.Fall;

            if (available.HasJump && input.Jump)
                return CharacterState.Jump;

            if (!input.Crouch)
            {
                return CharacterState.Grounded; 
            }

            return CharacterState.Crouch;
        }
    }
}
