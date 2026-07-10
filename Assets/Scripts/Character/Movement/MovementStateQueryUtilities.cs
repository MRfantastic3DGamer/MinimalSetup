using AI.AIRuntimeDataModels;
using Unity.Entities;
using Unity.Mathematics;

namespace Character.Movement
{
    /// <summary>
    /// Normalizes modular character movement state into pooled <see cref="MovementStateResultData"/> fields.
    /// </summary>
    public static class MovementStateQueryUtilities
    {
        public static MovementStateResultData Pack(
            Entity entity,
            in CurrentStateComponent currentState,
            in CharacterInput input,
            in MovementStateQueryLookups lookups)
        {
            ExtractPooledFields(
                entity,
                in currentState,
                in lookups,
                out var statePhase,
                out var stateTime,
                out var stateScalar,
                out var isRunning);

            var verticalVelocity = 0f;
            if (lookups.CharacterBody.HasComponent(entity))
            {
                verticalVelocity = lookups.CharacterBody[entity].RelativeVelocity.y;
            }

            return new MovementStateResultData
            {
                IsValid = 1,
                CurrentState = (byte)currentState.CurrentState,
                PreviousState = (byte)currentState.PreviousState,
                IsSprinting = input.Sprint ? (byte)1 : (byte)0,
                IsRunning = isRunning ? (byte)1 : (byte)0,
                TimeInState = currentState.TimeInState,
                JumpBufferTimer = currentState.JumpBufferTimer,
                MovementInputMagnitude = math.length(input.Movement),
                StatePhase = statePhase,
                StateTime = stateTime,
                StateScalar = stateScalar,
                VerticalVelocity = verticalVelocity,
            };
        }

        public static void ExtractPooledFields(
            Entity entity,
            in CurrentStateComponent currentState,
            in MovementStateQueryLookups lookups,
            out int statePhase,
            out float stateTime,
            out float stateScalar,
            out bool isRunning)
        {
            statePhase = 0;
            stateTime = currentState.TimeInState;
            stateScalar = 0f;
            isRunning = false;

            switch (currentState.CurrentState)
            {
                case CharacterState.Idle:
                    if (lookups.IdleVariables.HasComponent(entity))
                    {
                        stateTime = lookups.IdleVariables[entity].TimeIdle;
                    }
                    return;
                case CharacterState.Grounded:
                    if (lookups.GroundedVariables.HasComponent(entity))
                    {
                        var grounded = lookups.GroundedVariables[entity];
                        stateTime = grounded.TimeSinceGrounded;
                        stateScalar = grounded.CurrentSpeed;
                        isRunning = grounded.IsRunning;
                    }
                    return;
                case CharacterState.Jump:
                    if (lookups.JumpVariables.HasComponent(entity))
                    {
                        stateTime = lookups.JumpVariables[entity].TimeSinceJumpPressed;
                    }
                    return;
                case CharacterState.Fall:
                    if (lookups.FallVariables.HasComponent(entity))
                    {
                        stateScalar = lookups.FallVariables[entity].MinVerticalVelocity;
                    }
                    return;
                case CharacterState.Crouch:
                    if (lookups.CrouchVariables.HasComponent(entity))
                    {
                        stateScalar = lookups.CrouchVariables[entity].CurrentCrouchAmount;
                    }
                    return;
                case CharacterState.JumpingMovement:
                    if (lookups.JumpingMovementVariables.HasComponent(entity))
                    {
                        var jumping = lookups.JumpingMovementVariables[entity];
                        statePhase = (int)jumping.Phase;
                        stateTime = jumping.TimeInPhase;
                        stateScalar = jumping.TimeInAir;
                    }
                    return;
                case CharacterState.LedgeClimb:
                    if (lookups.LedgeClimbVariables.HasComponent(entity))
                    {
                        var ledge = lookups.LedgeClimbVariables[entity];
                        statePhase = (int)ledge.Phase;
                        stateTime = ledge.PhaseTimer;
                    }
                    return;
                case CharacterState.LadderClimb:
                    if (lookups.LadderClimbVariables.HasComponent(entity))
                    {
                        var ladder = lookups.LadderClimbVariables[entity];
                        statePhase = ladder.HasValidSurface ? 1 : 0;
                        stateScalar = math.length(ladder.ClimbDirection);
                    }
                    return;
                default:
                    return;
            }
        }
    }
}
