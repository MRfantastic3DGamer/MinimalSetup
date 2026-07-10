using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using UnityEngine;

namespace AI.GOAP.Actions.Actuator.Interact
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct InteractionSlotUsageConfig
    {
        [HideInInspector]
        public ushort QueryDefinitionIndex;

        [HideInInspector]
        public UtilityAIResultField ResultField;

        public float ApproachStoppingDistance;

        public float SnapStoppingDistance;

        public float SpeedMultiplier;

        public float DestinationUpdateInterval;

        public bool TrackMovingTarget;

        public bool UseDirectMovementInput;

        public static InteractionSlotUsageConfig Default => new()
        {
            QueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
            ResultField = UtilityAIResultField.None,
            ApproachStoppingDistance = 0.5f,
            SnapStoppingDistance = 0.15f,
            SpeedMultiplier = 1f,
            DestinationUpdateInterval = 0.2f,
            TrackMovingTarget = false,
            UseDirectMovementInput = false,
        };
    }
}
