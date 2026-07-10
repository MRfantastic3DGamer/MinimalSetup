using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using Item;
using UnityEngine;

namespace AI.GOAP.Actions.Actuator.Equipment
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct EquipFromInventoryConfig : IActuatorConfig
    {
        public static int VariableStateIndex => ActuatorVariableStateIndices.Volatile;

        [HideInInspector]
        public ushort ItemQueryDefinitionIndex;
        [BoneTypeId]
        public byte BoneTypeId;
        private byte _pad0;
        [HideInInspector]
        public UtilityAIResultField ItemResultField;
        public int Animation;
        public float SwitchTime;

        public static EquipFromInventoryConfig Default => new()
        {
            ItemQueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
            ItemResultField = UtilityAIResultField.ItemContainerMatchedType,
            SwitchTime = 0.35f,
        };
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct EquipFromInventoryVariables : IActuatorVariableState
    {
        public float ElapsedTime;
        public byte SwitchApplied;

        public static EquipFromInventoryVariables Default => default;
    }
}
