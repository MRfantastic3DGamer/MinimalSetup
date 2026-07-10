using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;

namespace AI.GOAP.Actions.Actuator.FollowSchedule
{
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct FollowScheduleVariables : IActuatorVariableState
    {
        public int CurrentStepIndex;
        public float TimeAtStep;
        public bool ReachedStep;
        /// <summary>Last <see cref="ScheduleResultData.PathNameHash"/> from the query; resets the step loop when the path identity changes.</summary>
        public uint StepLoopPathHashCache;

        public static FollowScheduleVariables Default => new()
        {
            CurrentStepIndex = 0,
            TimeAtStep = 0f,
            ReachedStep = false,
            StepLoopPathHashCache = 0u,
        };
    }
}
