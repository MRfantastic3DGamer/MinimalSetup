using Unity.Entities;
using Unity.Mathematics;

namespace Character.Ragdoll
{
    /// <summary>
    /// Enableable tag on the simulation character. When enabled, the character enters ragdoll simulation
    /// and AI / KCC / animated locomotion are suspended until disabled again.
    /// </summary>
    public struct RagdollingTag : IComponentData, IEnableableComponent
    {
    }

    public enum RagdollPhase : byte
    {
        Passive = 0,
        Active = 1,
        Recovering = 2,
    }

    public struct RagdollRuntimeState : IComponentData
    {
        public RagdollPhase Phase;
        public float RecoveryTimer;
        public float RecoveryDuration;
        public byte WasOnBack;
        public byte HasValidHistory;
    }

    public struct RagdollDefinitionBlobReference : IComponentData
    {
        public BlobAssetReference<RagdollDefinitionBlob> Blob;
    }

    public struct RagdollBoneElement : IBufferElementData
    {
        public Entity BoneEntity;
        public int PresentationBoneIndex;
    }

    public struct RagdollBoneHistoryElement : IBufferElementData
    {
        public float3 Position;
        public quaternion Rotation;
    }

    public struct RagdollJointElement : IBufferElementData
    {
        public Entity JointEntity;
    }

    public struct RagdollStateConfig
    {
        public float RecoveryBlendDuration;
        public int PelvisBoneIndex;
        public float HardLandingImpactSpeed;
    }

    public struct RagdollDefinitionBlob
    {
        public BlobArray<RagdollBoneDefinition> Bones;
        public BlobArray<RagdollJointDefinition> Joints;
        public int PelvisBoneIndex;
    }

    public struct RagdollBoneDefinition
    {
        public int ParentBoneIndex;
        public float3 LocalPosition;
        public quaternion LocalRotation;
        public RagdollColliderShape Collider;
        public float Mass;
    }

    public enum RagdollColliderShapeType : byte
    {
        None = 0,
        Sphere = 1,
        Capsule = 2,
        Box = 3,
    }

    public struct RagdollColliderShape
    {
        public RagdollColliderShapeType Type;
        public float3 Center;
        public float3 Size;
        public int CapsuleDirection;
    }

    public struct RagdollJointDefinition
    {
        public int ParentBoneIndex;
        public int ChildBoneIndex;
        public float3 PositionLocal;
        public float3 PositionInParent;
        public float3 TwistAxisLocal;
        public float3 TwistAxisInParent;
        public float3 PerpendicularAxisLocal;
        public float3 PerpendicularAxisInParent;
        public float MaxConeAngleRadians;
        public float MinPerpendicularAngleRadians;
        public float MaxPerpendicularAngleRadians;
        public float MinTwistAngleRadians;
        public float MaxTwistAngleRadians;
    }
}
