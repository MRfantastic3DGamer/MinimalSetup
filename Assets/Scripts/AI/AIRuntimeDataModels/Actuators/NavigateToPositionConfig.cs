using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using UnityEngine;
using UnityEngine.Serialization;

namespace AI.GOAP.Actions.Actuator.NavigateToPosition
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NavigateToPositionConfig : IActuatorConfig
    {
        public static int VariableStateIndex => ActuatorVariableStateIndices.Volatile;

        [Tooltip("Distance at which the agent considers itself arrived")]
        public float StoppingDistance;

        [Tooltip("If enabled, continuously updates destination for moving targets")]
        public bool TrackMovingTarget;

        [Tooltip("Minimum time between destination updates (only applies if tracking moving targets)")]
        public float DestinationUpdateInterval;

        [Tooltip("If enabled, marks action as complete when arriving at destination")]
        public bool CompleteOnArrival;

        [Tooltip("Speed multiplier for this navigation action (1.0 = normal speed)")]
        public float SpeedMultiplier;

        [Tooltip("If enabled, this actuator writes CharacterInput.Movement directly instead of using navigation output.")]
        public bool UseDirectMovementInput;

        [HideInInspector]
        public ushort QueryDefinitionIndex;

        [HideInInspector]
        public UtilityAIResultField ResultField;

        public static NavigateToPositionConfig Default => new()
        {
            StoppingDistance = 0.5f,
            TrackMovingTarget = false,
            DestinationUpdateInterval = 0.2f,
            CompleteOnArrival = true,
            SpeedMultiplier = 1f,
            UseDirectMovementInput = false,
            QueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
            ResultField = UtilityAIResultField.None
        };
    }
}
