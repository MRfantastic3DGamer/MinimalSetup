using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using UnityEngine;

namespace AI.GOAP.Actions.Actuator.PlayAnimation
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct PlayAnimationConfig : IActuatorConfig
    {
        public static int VariableStateIndex => ActuatorVariableStateIndices.Volatile;

        public int Animation;

        public bool Loop;

        [Tooltip("Action completes after this duration when Complete On Duration is enabled. 0 = no auto completion.")]
        public float Duration;

        public bool CompleteOnDuration;

        [Tooltip("When enabled, action cannot be interrupted until completion.")]
        public bool PreventInterruptionUntilComplete;

        [Tooltip("Zeroes movement input while action is active.")]
        public bool LockMovement;

        public bool EnableHitboxes;

        public float HitboxStartTime;

        public float HitboxEndTime;

        public float HitPower;

        [Tooltip("Cooldown per source collider + target collider + source/target entity pair.")]
        public float HitCooldown;

        public bool AllowFriendlyFire;

        [Tooltip("If enabled, cooldown history resets for every new attack activation.")]
        public bool CooldownPerAttackInstance;

        [HideInInspector]
        public ushort QueryDefinitionIndex;

        [HideInInspector]
        public UtilityAIResultField ResultField;

        public static PlayAnimationConfig Default => new()
        {
            Animation = 0,
            Loop = false,
            Duration = 0.8f,
            CompleteOnDuration = true,
            PreventInterruptionUntilComplete = true,
            LockMovement = true,
            EnableHitboxes = false,
            HitboxStartTime = 0.12f,
            HitboxEndTime = 0.4f,
            HitPower = 10f,
            HitCooldown = 0.15f,
            AllowFriendlyFire = false,
            CooldownPerAttackInstance = true,
            QueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
            ResultField = UtilityAIResultField.None
        };
    }
}
