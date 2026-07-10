using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;

namespace AI.GOAP.Actions.Actuator.Interact
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct InteractionConfig
    {
        public ushort QueryDefinitionIndex;
        public UtilityAIResultField ResultField;

        public static InteractionConfig Default => new()
        {
            QueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
            ResultField = UtilityAIResultField.None
        };
    }


    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct InteractionVariables
    {
        public static InteractionVariables Default => new();
    }
}