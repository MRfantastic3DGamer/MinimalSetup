using Unity.CharacterController;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics.Authoring;

namespace AI.AIRuntimeDataModels
{
    public enum CharacterState : byte
    {
        None = 0,
        Idle = 1,
        Grounded = 2,    // Walk/Run
        Jump = 3,
        Fall = 4,
        Crouch = 5,
        Dash = 6,
        WallSlide = 7,
        Interact = 8,
        LedgeClimb = 9,
        Ragdolling = 10,
        JumpingMovement = 11,
        LadderClimb = 12,
    }

    public struct AvailableStatesComponent : IComponentData
    {
        public bool HasIdle;
        public bool HasGrounded;
        public bool HasJump;
        public bool HasFall;
        public bool HasCrouch;
        public bool HasDash;
        public bool HasWallSlide;
        public bool HasInteract;
        public bool HasLedgeClimb;
        public bool HasLadderClimb;
        public bool HasRagdolling;
        public bool HasJumpingMovement;
    }

    public struct CurrentStateComponent : IComponentData
    {
        public CharacterState CurrentState;
        public CharacterState PreviousState;
        public float TimeInState; // For state duration tracking
        public float JumpBufferTimer; // Tracks buffered jump input
    }

    // Shared physics settings required by KinematicCharacterUtilities
    public struct ModularCharacterComponent : IComponentData
    {
        public float3 Gravity;
        public BasicStepAndSlopeHandlingParameters StepAndSlopeHandling;
        public float RotationSharpness;
        public float WaistHeight; // Height of the waist bone from character root
        
        // Model Root Orientation (for procedural animations and character-specific calculations)
        public float3 ModelRootForward; // Forward axis of character model root
        public float3 ModelRootUp;      // Up axis of character model root
        
        // Tags for filtering
        public CustomPhysicsBodyTags IgnoreCollisionsTag;
        public CustomPhysicsBodyTags IgnoreGroundingTag;
        public CustomPhysicsBodyTags IgnoreStepHandlingTag;
        public PhysicsCategoryTags LedgeCategory;
        public CustomPhysicsBodyTags ClimbableTag;

        public static ModularCharacterComponent GetDefault()
        {
            return new ModularCharacterComponent
            {
                Gravity = new float3(0f, -15f, 0f),
                StepAndSlopeHandling = BasicStepAndSlopeHandlingParameters.GetDefault(),
                RotationSharpness = 10f,
                WaistHeight = 1f,
                ModelRootForward = new float3(0f, 0f, 1f),  // Standard Z forward
                ModelRootUp = new float3(0f, 1f, 0f),        // Standard Y up
                IgnoreCollisionsTag = CustomPhysicsBodyTags.Nothing,
                IgnoreGroundingTag = CustomPhysicsBodyTags.Nothing,
                IgnoreStepHandlingTag = CustomPhysicsBodyTags.Nothing,
                LedgeCategory = new PhysicsCategoryTags { Category30 = true },
                ClimbableTag = CustomPhysicsBodyTags.Nothing,
            };
        }
    }
}
