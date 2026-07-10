using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using Unity.Mathematics;

namespace AI.GOAP.Actions.Actuator.NavigateToPosition
{
    /// <summary>
    /// Runtime variables for the NavigateToPosition actuator.
    /// Mutable state that changes during execution.
    /// Must fit within 64 bytes for packing.
    /// </summary>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct NavigateToPositionVariables : IActuatorVariableState
    {
        /// <summary>
        /// Current navigation destination.
        /// </summary>
        public float3 CurrentDestination;
        
        /// <summary>
        /// Time since last destination update.
        /// </summary>
        public float TimeSinceDestinationUpdate;
        
        /// <summary>
        /// Whether navigation is currently active.
        /// </summary>
        public bool IsNavigating;
        
        /// <summary>
        /// Whether the destination has been reached.
        /// </summary>
        public bool HasReachedDestination;
        
        /// <summary>
        /// Distance to target at last update.
        /// </summary>
        public float LastDistanceToTarget;

        public static NavigateToPositionVariables Default => new()
        {
            CurrentDestination = float3.zero,
            TimeSinceDestinationUpdate = 0f,
            IsNavigating = false,
            HasReachedDestination = false,
            LastDistanceToTarget = float.MaxValue
        };
    }
}
