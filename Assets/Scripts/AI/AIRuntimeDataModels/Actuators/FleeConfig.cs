using System;
using System.Runtime.InteropServices;
using AI.AIRuntimeDataModels;
using UnityEngine;

namespace AI.GOAP.Actions.Actuator.Flee
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct FleeConfig : IActuatorConfig
    {
        public static int VariableStateIndex => ActuatorVariableStateIndices.Volatile;

        [HideInInspector]
        public ushort QueryDefinitionIndex;

        public float SafeDistance;

        public float SprintMultiplier;

        public float EscapeDestinationOffset;

        [Tooltip("If enabled, writes CharacterInput.Movement; otherwise uses AgentBody.SetDestination.")]
        public bool UseDirectMovementInput;

        [Tooltip("If enabled and a physics world is available, rotates escape direction when a ray along the path hits geometry.")]
        public bool AvoidObstaclesWithRaycast;

        public float ObstacleRaycastLength;

        public static FleeConfig Default => new()
        {
            QueryDefinitionIndex = ActuatorQueryBinding.InvalidQueryDefinitionIndex,
            SafeDistance = 4f,
            SprintMultiplier = 1.35f,
            EscapeDestinationOffset = 5f,
            UseDirectMovementInput = false,
            AvoidObstaclesWithRaycast = true,
            ObstacleRaycastLength = 3f,
        };
    }
}
