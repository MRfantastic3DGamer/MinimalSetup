using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;

namespace AI.GOAP.Actions.Actuator.ReserveSlot
{
    /// <summary>
    /// Runtime variables for the ReserveSlot actuator.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ReserveSlotVariables : IActuatorVariableState
    {
        /// <summary>
        /// Whether a reservation request has been created (avoids duplicate requests).
        /// </summary>
        public bool ReservationRequested;

        public static ReserveSlotVariables Default => new()
        {
            ReservationRequested = false
        };
    }
}
