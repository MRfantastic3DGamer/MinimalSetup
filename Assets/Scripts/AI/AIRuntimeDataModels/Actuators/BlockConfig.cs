using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using UnityEngine;

namespace AI.GOAP.Actions.Actuator.Block
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct BlockConfig : IActuatorConfig
    {
        public static int VariableStateIndex => ActuatorVariableStateIndices.Volatile;

        [Tooltip("Duration in seconds (0 = block until interrupted)")]
        public float Duration;

        [Tooltip("If enabled, stops any active navigation while blocking")]
        public bool StopNavigation;

        public int BlockAnimation;

        [Tooltip("Clears NotificationStatus when the block action ends")]
        public bool ClearNotificationOnExit;

        [HideInInspector]
        public ushort QueryDefinitionIndex;

        [HideInInspector]
        public UtilityAIResultField ResultField;

        [Range(0f, 1f)]
        public float BaseUrgency;

        [Range(0f, 1f)]
        public float DistanceUrgencyWeight;

        [Tooltip("Meters — distance at which the distance term reaches zero")]
        public float DistanceFalloffMax;

        [Range(0f, 1f)]
        public float VitalityUrgencyWeight;

        [Tooltip("Vitality value treated as full health for scaling")]
        public float VitalityReference;

        public float UrgencyClampMax;

        public static BlockConfig Default => new()
        {
            Duration = 0f,
            StopNavigation = true,
            BlockAnimation = 0,
            ClearNotificationOnExit = true,
            QueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
            ResultField = UtilityAIResultField.None,
            BaseUrgency = 0.2f,
            DistanceUrgencyWeight = 0.5f,
            DistanceFalloffMax = 15f,
            VitalityUrgencyWeight = 0.3f,
            VitalityReference = 100f,
            UrgencyClampMax = 1f,
        };
    }
}
