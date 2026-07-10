using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using AI.GOAP.Actions.Actuator.Interact;
using Unity.Entities;

namespace AI.GOAP.Actions.Actuator.Mechanism
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct TriggerMechanismSwitchConfig : IActuatorConfig
    {
        public static int VariableStateIndex => ActuatorVariableStateIndices.Volatile;

        public InteractionSlotUsageConfig SlotUsage;

        public static TriggerMechanismSwitchConfig Default => new()
        {
            SlotUsage = InteractionSlotUsageConfig.Default,
        };
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct TriggerMechanismSwitchVariables : IActuatorVariableState
    {
        public InteractionSlotUsageVariables SlotUsage;
        public bool RequestSubmitted;
        public byte PendingTargetStableStateId;
        public Entity PendingMechanismRoot;

        public static TriggerMechanismSwitchVariables Default => new()
        {
            SlotUsage = InteractionSlotUsageVariables.Default,
            RequestSubmitted = false,
            PendingTargetStableStateId = 0,
            PendingMechanismRoot = Entity.Null,
        };
    }
}
