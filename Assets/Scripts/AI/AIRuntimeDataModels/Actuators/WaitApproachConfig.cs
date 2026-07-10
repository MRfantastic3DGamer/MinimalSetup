using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using Unity.Mathematics;
using UnityEngine;

namespace AI.GOAP.Actions.Actuator.Wait
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct WaitApproachConfig
    {
        [HideInInspector]
        public ushort QueryDefinitionIndex;

        public float StoppingDistance;

        public float SpeedMultiplier;

        public bool UseDirectMovementInput;

        public bool TrackMovingTarget;

        public float DestinationUpdateInterval;

        [Tooltip("Planar alignment tolerance in radians before starting the wait timer.")]
        public float FacingAngleTolerance;

        public static WaitApproachConfig Default => new()
        {
            QueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
            StoppingDistance = 0.5f,
            SpeedMultiplier = 1f,
            UseDirectMovementInput = false,
            TrackMovingTarget = false,
            DestinationUpdateInterval = 0.2f,
            FacingAngleTolerance = math.radians(5f),
        };
    }
}
