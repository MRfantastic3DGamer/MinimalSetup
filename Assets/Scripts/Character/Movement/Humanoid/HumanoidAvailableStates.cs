using AI.AIRuntimeDataModels;

namespace Character.Movement
{
    public static class HumanoidAvailableStates
    {
        public static readonly AvailableStatesComponent All = new AvailableStatesComponent
        {
            HasIdle = true,
            HasGrounded = true,
            HasJump = true,
            HasFall = true,
            HasCrouch = true,
            HasDash = false,
            HasWallSlide = false,
            HasInteract = false,
            HasLedgeClimb = true,
            HasLadderClimb = true,
            HasRagdolling = true,
        };
    }
}
