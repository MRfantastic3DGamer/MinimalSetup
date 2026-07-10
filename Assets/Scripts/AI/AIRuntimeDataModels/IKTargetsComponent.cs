using Unity.Entities;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    public struct IKTargetsComponent : IComponentData
    {
        // Left Hand
        public float3 leftHandTargetPos;      // relative to character root
        public quaternion leftHandTargetRot;
        public float3 leftHandHintPos;        // relative to character root
        public float leftHandWeight;          // 0-1
    
        // Right Hand
        public float3 rightHandTargetPos;
        public quaternion rightHandTargetRot;
        public float3 rightHandHintPos;
        public float rightHandWeight;
    
        // Left Foot
        public float3 leftFootTargetPos;
        public quaternion leftFootTargetRot;
        public float3 leftFootHintPos;
        public float leftFootWeight;
    
        // Right Foot
        public float3 rightFootTargetPos;
        public quaternion rightFootTargetRot;
        public float3 rightFootHintPos;
        public float rightFootWeight;
    }
}
