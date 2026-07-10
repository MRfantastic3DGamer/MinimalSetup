using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using Unity.Entities;

namespace AI.Sensor.Components
{
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NotificationStatus : IComponentData, IEnableableComponent
    {
        public NotificationResultData NotificationData;

        public bool HasNotification => NotificationData.type != NotificationType.None;

        public static NotificationStatus Empty => new(){};
    }
}
