using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;

namespace AI.GOAP.Actions.Actuator.PlayAnimation
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct PlayAnimationVariables : IActuatorVariableState
    {
        public float ElapsedTime;
        public bool HitboxWindowActive;

        public static PlayAnimationVariables Default => new()
        {
            ElapsedTime = 0f,
            HitboxWindowActive = false
        };
    }
}
