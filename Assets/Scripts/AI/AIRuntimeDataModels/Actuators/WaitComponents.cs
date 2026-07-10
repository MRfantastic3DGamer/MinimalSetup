using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;

namespace AI.GOAP.Actions.Actuator.Wait
{
    /// <summary>
    /// Runtime variables for the Wait actuator.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct WaitVariables : IActuatorVariableState
    {
        public WaitPositionUsageVariables Prep;

        /// <summary>
        /// Time spent waiting after prep completes.
        /// </summary>
        public float TimeWaited;
        
        /// <summary>
        /// Whether the wait is complete.
        /// </summary>
        public bool IsComplete;

        public static WaitVariables Default => new()
        {
            Prep = WaitPositionUsageVariables.Default,
            TimeWaited = 0f,
            IsComplete = false
        };
    }
}
