using Unity.Entities;
using Unity.Mathematics;

namespace Character.ModularStates
{
    public enum LedgeClimbPhase : byte
    {
        Approach = 0,
        Hang = 1,
        MantleRise = 2,
        MantleStepForward = 3,
    }

    public struct LedgeClimbStateConfig
    {
        public float LedgeForwardDistance;
        public float LedgeMinHeight;
        public float LedgeMaxHeight;
        public float SurfaceProbingHeight;
        public float LedgeSideProbingLength;
        public float LedgeMoveSpeed;
        public float LedgeRotationSharpness;
        public float LedgeGrabBlockDuration;
        public float ApproachDuration;
        public float RiseDuration;
        public float StepForwardDuration;
        public float StandForwardOffset;
    }

    public struct LedgeClimbStateVariables : IComponentData
    {
        public LedgeClimbPhase Phase;
        public float PhaseTimer;
        public float LedgeGrabBlockTimer;
        public bool PreviousJumpHeld;
        public bool MustExitLedge;
        public float3 StartPosition;
        public float3 WallContactPoint;
        public float3 SurfaceFootPoint;
        public float3 StandPoint;
        public float3 Forward;
        public float3 WallNormal;
        public float3 SurfaceNormal;
        public float3 LedgeDirection;
        public bool IsDropping;
        public bool IsWallLeaping;
    }

    public struct LedgeProbeResult
    {
        public bool Success;
        public bool HasCollider;
        public float3 ForwardRayStart;
        public float3 ForwardRayEnd;
        public bool ForwardRayHit;
        public float3 ForwardHitPosition;
        public float3 ForwardHitNormal;
        public bool FaceDirectionValid;
        public float3 FaceDirection;
        public float3 SurfaceRayStart;
        public float3 SurfaceRayEnd;
        public bool SurfaceRayHit;
        public float3 SurfaceHitPosition;
        public float3 SurfaceHitNormal;
        public float HeightAboveFeet;
        public float LedgeMinHeight;
        public float LedgeMaxHeight;
        public bool HeightInRange;
        public float3 LedgeEdge;
        public float3 WallContactPoint;
        public float3 SurfaceFootPoint;
        public float3 StandPoint;
        public bool StandPointObstructed;
        public float3 StandObstructionCastStart;
        public float3 StandObstructionCastEnd;
        public bool StandObstructionBlockingHit;
        public float3 StandObstructionBlockingHitNormal;
        public float3 LedgeDirection;
    }
}
