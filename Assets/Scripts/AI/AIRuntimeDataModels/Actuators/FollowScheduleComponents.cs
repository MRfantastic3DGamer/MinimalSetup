using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using UnityEngine;

namespace AI.GOAP.Actions.Actuator.FollowSchedule
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ScheduleQueryBinding
    {
        [HideInInspector]
        public ushort QueryDefinitionIndex;

        public static ScheduleQueryBinding Default => new()
        {
            QueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
        };
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct FollowScheduleComponents : IActuatorConfig
    {
        public static int VariableStateIndex => 0;

        public float ArrivalDistance;

        public float SpeedMultiplier;

        public bool Loop;

        public ScheduleQueryBinding scheduleQuery;

        public static FollowScheduleComponents Default => new()
        {
            ArrivalDistance = 0.5f,
            SpeedMultiplier = 1f,
            Loop = true,
            scheduleQuery = ScheduleQueryBinding.Default,
        };
    }
}
