using System;
using UnityEngine;

namespace Character.Movement
{
    [Serializable]
    public class CharacterMovementDebugSettings
    {
        [Tooltip("Master toggle for movement state debug drawing on Character authoring objects.")]
        public bool Enabled = true;

        [Tooltip("Draw gizmos even when the Character is not selected.")]
        public bool DrawWhenNotSelected;

        [Tooltip("Draw configured state previews while not in Play mode.")]
        public bool DrawInEditMode = true;

        [Tooltip("Draw runtime state data while in Play mode.")]
        public bool DrawInPlayMode = true;

        [Tooltip("Waist height, facing, and shared locomotion references.")]
        public bool Core = true;

        public bool Idle;

        public bool Grounded = true;

        public bool Jump = true;

        public bool Fall = true;

        public bool Crouch = true;

        public bool LedgeClimb = true;

        [Tooltip("Interaction slot positions baked from CharacterData.")]
        public bool InteractionSlots = true;

        [Tooltip("Master toggle for live physics collision probe drawing in Play mode.")]
        public bool CollisionProbes;

        [Tooltip("Ledge climb forward wall ray, surface ray, and stand-point obstruction check.")]
        public bool CollisionLedgeClimb = true;

        [Tooltip("Reserved for future grounded collision probes.")]
        public bool CollisionGrounded;

        [Tooltip("Reserved for future idle collision probes.")]
        public bool CollisionIdle;

        [Tooltip("Reserved for future jump collision probes.")]
        public bool CollisionJump;

        [Tooltip("Reserved for future fall collision probes.")]
        public bool CollisionFall;

        [Tooltip("Reserved for future crouch collision probes.")]
        public bool CollisionCrouch;

        private bool ShowCollisionProbes => Enabled && CollisionProbes;

        public bool ShouldDraw(bool isSelected, bool isPlaying)
        {
            if (!Enabled)
            {
                return false;
            }

            if (!isSelected && !DrawWhenNotSelected)
            {
                return false;
            }

            return isPlaying ? DrawInPlayMode : DrawInEditMode;
        }
    }
}
