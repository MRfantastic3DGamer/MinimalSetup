using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;

namespace AI.GOAP.Actions.Actuator.Interact
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct EatVariables : IActuatorVariableState
    {
        public InteractionSlotUsageVariables SlotUsage;

        public static EatVariables Default => new()
        {
            SlotUsage = InteractionSlotUsageVariables.Default
        };
    }
}
