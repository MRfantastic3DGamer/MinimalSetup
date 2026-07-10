using System.Runtime.InteropServices;

namespace AI.GOAP.Actions.Actuator.SendNotification
{
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SendNotificationVariables
    {
        public float TimeWaited;
        public bool IsComplete;
        public bool NotificationSet;

        public static SendNotificationVariables Default => new()
        {
            TimeWaited = 0f,
            IsComplete = false,
            NotificationSet = false,
        };
    }
}
