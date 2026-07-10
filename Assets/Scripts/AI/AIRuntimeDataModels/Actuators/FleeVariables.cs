using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using Unity.Mathematics;

namespace AI.GOAP.Actions.Actuator.Flee
{
    /// <summary>
    /// Runtime state for <see cref="FleeFunctions"/>.
    /// </summary>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct FleeVariables : IActuatorVariableState
    {
        public float3 EscapeDestination;

        public static FleeVariables Default => new()
        {
            EscapeDestination = float3.zero,
        };
    }
}
