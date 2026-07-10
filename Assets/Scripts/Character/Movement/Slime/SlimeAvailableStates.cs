using AI.AIRuntimeDataModels;

namespace Character.Movement
{
    public static class SlimeAvailableStates
    {
        public static readonly AvailableStatesComponent All = new AvailableStatesComponent
        {
            HasIdle = true,
            HasJumpingMovement = true,
            HasGrounded = false,
            HasJump = false,
            HasFall = false,
            HasCrouch = false,
            HasDash = false,
            HasWallSlide = false,
            HasInteract = false,
            HasLedgeClimb = false,
            HasLadderClimb = false,
            HasRagdolling = false,
        };
    }
}
