using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;

namespace Doors
{
    public struct Door : IComponentData
    {
        public float OpenAmount;
        public float OpenSpeed;
        public float CloseSpeed;
        public float AutoCloseDelay;
        public float TimeSinceLastUse;
        public bool OpenRequested;
        public bool TargetOpen;
    }

    public struct DoorLink : IComponentData
    {
        public float3 Center;
        public float MatchRadiusSq;
    }

    public struct DoorHinge : IComponentData
    {
        public Entity Door;
        public quaternion ClosedRot;
        public quaternion OpenRot;
    }

    public struct DoorHingeColliderState : IComponentData
    {
        public CollisionFilter RestoredFilter;
        public byte IsSuppressed;
    }

    public struct DoorPrompt : IComponentData
    {
        public float4x4 LocalPose;
    }
}
