using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using UnityEngine;

namespace AI.GOAP.Actions.Actuator.ReserveSlot
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ReserveSlotConfig : IActuatorConfig
    {
        public static int VariableStateIndex => ActuatorVariableStateIndices.Volatile;

        [Tooltip("Filter slots by interaction type. None = any type.")]
        public InteractionType Filter;

        [HideInInspector]
        public ushort QueryDefinitionIndex;

        [HideInInspector]
        public UtilityAIResultField ResultField;

        public static ReserveSlotConfig Default => new()
        {
            Filter = InteractionType.None,
            QueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
            ResultField = UtilityAIResultField.None
        };
    }
}
