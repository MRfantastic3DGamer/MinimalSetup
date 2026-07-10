using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using Item;

namespace AI.GOAP.Actions.Actuator.Equipment
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct UnequipToInventoryConfig : IActuatorConfig
    {
        public static int VariableStateIndex => ActuatorVariableStateIndices.Volatile;

        [BoneTypeId]
        public byte BoneTypeId;
        private byte _pad0;
        private ushort _pad1;
        public int Animation;
        public float SwitchTime;

        public static UnequipToInventoryConfig Default => new()
        {
            SwitchTime = 0.35f,
        };
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct UnequipToInventoryVariables : IActuatorVariableState
    {
        public float ElapsedTime;
        public byte SwitchApplied;

        public static UnequipToInventoryVariables Default => default;
    }
}
