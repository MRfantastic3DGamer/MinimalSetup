using AI.AIRuntimeDataModels;
using Unity.CharacterController;

namespace Character.ModularStates
{
    public static class JumpStateFunctions
    {
        public static void OnEnter(
            ref JumpStateVariables variables,
            ref CurrentStateComponent currentState,
            ref KinematicCharacterBody body,
            in JumpStateConfig config
        )
        {
            variables.TimeSinceJumpPressed = 0f;
            variables.JumpRequestBuffered = false;
            
            // Apply Jump Impulse
            // Force Unground
            body.IsGrounded = false;
            // Reset vertical velocity first or add? Usually set for consistent height.
            // Using RelativeVelocity.y
            body.RelativeVelocity.y = config.JumpImpulse;
        }

        public static void OnExit(
            ref JumpStateVariables variables
        )
        {
        }

        public static void OnPhysicsUpdate(
            float deltaTime,
            in JumpStateConfig config,
            ref JumpStateVariables variables,
            in CharacterInput input,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body
        )
        {
            // Variable Jump Height: Cut velocity if jump released early
            if (!input.Jump && body.RelativeVelocity.y > 0)
            {
                 body.RelativeVelocity.y -= body.RelativeVelocity.y * config.VariableJumpHeightFactor * deltaTime * 60f; 
            }

            body.RelativeVelocity += ExternalCharacterForcesUtilities.GetVelocityDelta(externalForces, deltaTime);
        }

        public static void OnVariableUpdate(
            float deltaTime,
            ref JumpStateVariables variables
        )
        {
            variables.TimeSinceJumpPressed += deltaTime;
        }

        public static CharacterState EvaluateTransitions(
            in AvailableStatesComponent available,
            in JumpStateConfig config,
            in JumpStateVariables variables,
            in CharacterInput input,
            in CurrentStateComponent currentState,
            in KinematicCharacterBody body
        )
        {
            if (body.RelativeVelocity.y < 0)
                return CharacterState.Fall;
            
            if (body.IsGrounded && variables.TimeSinceJumpPressed > 0.1f)
                return CharacterState.Grounded;

            return CharacterState.Jump;
        }
    }
}
