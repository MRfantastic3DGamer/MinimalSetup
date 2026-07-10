using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public struct ProceduralAnimationComponent : IComponentData
{
    public float3 headLookTargetPos;      // relative to character root
    public float headLookWeight;          // 0-1
    
    public float3 torsoLookTargetPos;     // relative to character root
    public float torsoLookWeight;         // 0-1
    
    public float3 waistOffset;            // position offset relative to root
    public float waistWeight;             // 0-1
    
    public Quaternion characterTilt;      // rotation for tilting character from root bone
    public float characterTiltWeight;     // 0-1
}
