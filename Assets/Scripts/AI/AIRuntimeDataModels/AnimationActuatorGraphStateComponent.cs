using Unity.Entities;
using UnityEngine;

namespace AI.AIRuntimeDataModels
{
    public enum AnimationGraphPartType : byte
    {
        None = 0,
        Clip = 1,
        Grounded2D = 2
    }

    public struct AnimationActuatorGraphStateComponent : IComponentData
    {
        public int ActiveActuatorInstanceId;
        public AnimationGraphPartType GraphPartType;

        public static AnimationActuatorGraphStateComponent Default => new()
        {
            ActiveActuatorInstanceId = ActuatorMappingElement.InvalidInstanceId,
            GraphPartType = AnimationGraphPartType.None,
        };
    }

    /// <summary>
    /// Ferries <see cref="AvatarMask"/> references from bake to <see cref="PresentationBridge"/> (managed objects cannot live in blobs).
    /// </summary>
    public class ActuatorAnimationMaskTransport : IComponentData
    {
        public AvatarMask[] Masks;
        public bool[] Loops;
    }
}