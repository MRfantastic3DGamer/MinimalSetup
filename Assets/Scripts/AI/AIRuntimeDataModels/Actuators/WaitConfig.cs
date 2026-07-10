using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using UnityEngine;
using UnityEngine.Serialization;

namespace AI.GOAP.Actions.Actuator.Wait
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct WaitConfig : IActuatorConfig
    {
        public static int VariableStateIndex => ActuatorVariableStateIndices.Volatile;

        [Tooltip("Duration to wait in seconds (0 = wait indefinitely)")]
        public float Duration;

        [Tooltip("If enabled, stops any active navigation while waiting")]
        public bool StopNavigation;

        [FormerlySerializedAs("QueryDefinitionIndex")]
        [HideInInspector]
        public ushort LegacyQueryDefinitionIndex;

        [FormerlySerializedAs("ResultField")]
        [HideInInspector]
        public UtilityAIResultField LegacyResultField;

        [FormerlySerializedAs("waitAnimation")]
        public int waitAnimation;

        public WaitApproachConfig approach;

        public static WaitConfig Default => new()
        {
            Duration = 0f,
            StopNavigation = true,
            waitAnimation = 0,
            approach = WaitApproachConfig.Default,
        };
    }
}
