using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;

namespace AI.GOAP.Actions.Actuator.Block
{
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct BlockVariables : IActuatorVariableState
    {
        public float TimeElapsed;
        public bool IsComplete;
        public bool WasNotificationSet;
        public float LastUrgency;
        /// <summary>Copied from config on enter so OnExit can clear notification without packed config.</summary>
        public bool ClearNotificationOnExit;

        public static BlockVariables Default => new()
        {
            TimeElapsed = 0f,
            IsComplete = false,
            WasNotificationSet = false,
            LastUrgency = 0f,
            ClearNotificationOnExit = true,
        };
    }
}
