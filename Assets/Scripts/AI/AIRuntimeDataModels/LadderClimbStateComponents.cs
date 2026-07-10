using Unity.Entities;
using Unity.Mathematics;

namespace Character.ModularStates
{
    public struct LadderClimbStateConfig
    {
        public float DetectionDistance;
        public float ClimbingDistanceFromSurface;
        public float ClimbingSpeed;
        public float ClimbingMovementSharpness;
        public float ClimbingRotationSharpness;
        public float TopExitForwardOffset;
    }

    public struct LadderClimbStateVariables : IComponentData
    {
        public bool HasValidSurface;
        public bool PreviousJumpHeld;
        public float3 SurfaceNormal;
        public float3 SurfacePoint;
        public float3 ClimbDirection;
        public bool IsJumpingOff;
        public float3 JumpOffVelocity;
        public bool IsTopExiting;
        public float3 TopExitPosition;
    }
}
