using System;
using System.Runtime.InteropServices;
using UnityEngine.Serialization;
using AI.AIRuntimeDataModels;

namespace AI.GOAP.Actions.Actuator.Interact
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct EatConfig : IActuatorConfig
    {
        public static int VariableStateIndex => ActuatorVariableStateIndices.Volatile;

        [FormerlySerializedAs("interactionConfig")]
        public InteractionSlotUsageConfig slotUsage;
        public float SatietyIncreasePerSecond;
        public int Animation;

        public static EatConfig Default => new()
        {
            slotUsage = InteractionSlotUsageConfig.Default,
            SatietyIncreasePerSecond = 1.0f,
            Animation = 0
        };
    }
}
