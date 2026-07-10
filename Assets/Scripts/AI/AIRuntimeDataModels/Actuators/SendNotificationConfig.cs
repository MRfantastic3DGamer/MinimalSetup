using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using UnityEngine;

namespace AI.GOAP.Actions.Actuator.SendNotification
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SendNotificationConfig
    {
        [Tooltip("Duration to wait before sending the notification (0 = send immediately)")]
        public float Duration;

        [Tooltip("If enabled, stops any active navigation while waiting")]
        public bool StopNavigation;

        public int Animation;

        [HideInInspector]
        public NotificationType NotificationType;

        [HideInInspector]
        public ushort AgentsQueryDefinitionIndex;

        [HideInInspector]
        public int MemoryTypeId;

        public static SendNotificationConfig Default => new()
        {
            Duration = 0f,
            StopNavigation = true,
            Animation = 0,
            NotificationType = NotificationType.PropagateKnowledge,
            AgentsQueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
            MemoryTypeId = 0,
        };
    }
}
