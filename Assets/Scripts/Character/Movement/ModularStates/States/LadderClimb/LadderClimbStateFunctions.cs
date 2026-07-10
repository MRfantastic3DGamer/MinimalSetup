using AI.AIRuntimeDataModels;
using Unity.CharacterController;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Authoring;
using Unity.Transforms;

namespace Character.ModularStates
{
    public static class LadderClimbStateFunctions
    {
        const float DotProductSimilarityEpsilon = 0.999f;

        public struct ClimbSurfaceResult
        {
            public bool Success;
            public float3 SurfaceNormal;
            public float3 SurfacePoint;
            public float Distance;
        }

        public static bool TryDetectClimbableSurface(
            Entity entity,
            in PhysicsWorld physicsWorld,
            in PhysicsCollider physicsCollider,
            in LadderClimbStateConfig config,
            in ModularCharacterComponent modularConfig,
            float3 position,
            quaternion rotation,
            float scale,
            out ClimbSurfaceResult result)
        {
            result = default;

            if (modularConfig.ClimbableTag.Value == 0 || !physicsCollider.Value.IsCreated)
            {
                return false;
            }

            if (!TryFindClosestClimbableHit(
                    in physicsWorld,
                    entity,
                    in physicsCollider,
                    modularConfig.ClimbableTag,
                    position,
                    rotation,
                    scale,
                    config.DetectionDistance,
                    out RaycastHit closestHit))
            {
                return false;
            }

            result.Success = true;
            result.SurfaceNormal = closestHit.SurfaceNormal;
            result.SurfacePoint = closestHit.Position;
            result.Distance = closestHit.Fraction * config.DetectionDistance;
    
            return true;
        }

        public static bool TryBeginLadderClimb(
            Entity entity,
            in PhysicsWorld physicsWorld,
            in PhysicsCollider physicsCollider,
            in LadderClimbStateConfig config,
            in ModularCharacterComponent modularConfig,
            ref LadderClimbStateVariables variables,
            float3 position,
            quaternion rotation,
            float scale)
        {
            if (!TryDetectClimbableSurface(
                    entity,
                    in physicsWorld,
                    in physicsCollider,
                    in config,
                    in modularConfig,
                    position,
                    rotation,
                    scale,
                    out ClimbSurfaceResult surface))
            {
                return false;
            }

            variables.HasValidSurface = true;
            variables.SurfaceNormal = surface.SurfaceNormal;
            variables.SurfacePoint = surface.SurfacePoint;
            float3 up = new float3(0f, 1f, 0f);
            variables.ClimbDirection = math.normalizesafe(
                MathUtilities.ProjectOnPlane(up, surface.SurfaceNormal),
                up);
            variables.PreviousJumpHeld = false;
            return true;
        }

        public static void OnEnter(
            ref LadderClimbStateVariables variables,
            ref KinematicCharacterBody body,
            ref KinematicCharacterProperties characterProperties)
        {
            body.RelativeVelocity = float3.zero;
            body.IsGrounded = false;
            SetKinematicClimbMode(ref characterProperties, true);
        }

        public static void OnExit(
            ref LadderClimbStateVariables variables,
            ref KinematicCharacterProperties characterProperties)
        {
            SetKinematicClimbMode(ref characterProperties, false);
            variables = default;
        }

        public static void OnPhysicsUpdate(
            float deltaTime,
            Entity entity,
            in PhysicsWorld physicsWorld,
            in PhysicsCollider physicsCollider,
            in LadderClimbStateConfig config,
            in ModularCharacterComponent modularConfig,
            in CharacterInput input,
            ref LadderClimbStateVariables variables,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform)
        {
            body.IsGrounded = false;

            if (!TryDetectClimbableSurface(
                    entity,
                    in physicsWorld,
                    in physicsCollider,
                    in config,
                    in modularConfig,
                    localTransform.Position,
                    localTransform.Rotation,
                    localTransform.Scale,
                    out ClimbSurfaceResult surface))
            {
                variables.HasValidSurface = false;
                body.RelativeVelocity = float3.zero;
                return;
            }

            variables.HasValidSurface = true;
            variables.SurfaceNormal = surface.SurfaceNormal;
            variables.SurfacePoint = surface.SurfacePoint;

            float3 up = math.normalizesafe(body.GroundingUp, new float3(0f, 1f, 0f));
            float3 climbDirection = math.normalizesafe(
                MathUtilities.ProjectOnPlane(up, variables.SurfaceNormal),
                up);
            variables.ClimbDirection = climbDirection;

            float3 characterForward = MathUtilities.GetForwardFromRotation(localTransform.Rotation);
            float3 moveInput = new float3(input.Movement.x, 0f, input.Movement.z);
            float climbInput = 0f;
            if (math.lengthsq(moveInput) > 0.0001f)
            {
                climbInput = math.dot(math.normalizesafe(moveInput), math.normalizesafe(characterForward));
            }

            float3 targetVelocity = climbDirection * (climbInput * config.ClimbingSpeed);
            CharacterControlUtilities.InterpolateVelocityTowardsTarget(
                ref body.RelativeVelocity,
                targetVelocity,
                deltaTime,
                config.ClimbingMovementSharpness);
            body.RelativeVelocity = MathUtilities.ProjectOnPlane(body.RelativeVelocity, variables.SurfaceNormal);

            localTransform.Position += -surface.Distance * surface.SurfaceNormal;
            localTransform.Position += (GetCapsuleRadius(in physicsCollider, localTransform.Scale) - config.ClimbingDistanceFromSurface) *
                                       -surface.SurfaceNormal;
            localTransform.Position += body.RelativeVelocity * deltaTime;

            float3 targetUp = math.lengthsq(moveInput) > 0.0001f
                ? math.normalizesafe(MathUtilities.ProjectOnPlane(climbDirection, variables.SurfaceNormal), up)
                : up;
            quaternion targetRotation = quaternion.LookRotationSafe(-variables.SurfaceNormal, targetUp);
            localTransform.Rotation = math.slerp(
                localTransform.Rotation,
                targetRotation,
                MathUtilities.GetSharpnessInterpolant(config.ClimbingRotationSharpness, deltaTime));
        }

public static CharacterState EvaluateTransitions(
            Entity entity,
            in PhysicsWorld physicsWorld,
            in PhysicsCollider physicsCollider,
            in LadderClimbStateConfig config,
            in ModularCharacterComponent modularConfig,
            in CharacterInput input,
            ref LadderClimbStateVariables variables,
            in KinematicCharacterBody body,
            in LocalTransform localTransform)
        {
            bool jumpPressed = input.Jump && !variables.PreviousJumpHeld;
            variables.PreviousJumpHeld = input.Jump;

            if (jumpPressed || !variables.HasValidSurface)
            {
                if (jumpPressed)
                {
                    float3 up = math.normalizesafe(body.GroundingUp, new float3(0f, 1f, 0f));
                    float3 awayFromSurface = math.normalizesafe(variables.SurfaceNormal, up);
                    
                    variables.JumpOffVelocity = awayFromSurface * 4f + up * 5f;
                    variables.IsJumpingOff = true;
                }

                return CharacterState.Fall;
            }

            if (body.IsGrounded && math.dot(body.RelativeVelocity, variables.ClimbDirection) <= 0.01f)
            {
                return CharacterState.Grounded;
            }

            if (TryDetectTopExit(
                    entity,
                    in physicsWorld,
                    in physicsCollider,
                    in config,
                    in modularConfig,
                    in variables,
                    in body,
                    in localTransform,
                    out float3 exitPosition))
            {
                variables.TopExitPosition = exitPosition;
                variables.IsTopExiting = true;
                return CharacterState.Grounded;
            }

            return CharacterState.LadderClimb;
        }

        static bool TryDetectTopExit(
            Entity entity,
            in PhysicsWorld physicsWorld,
            in PhysicsCollider physicsCollider,
            in LadderClimbStateConfig config,
            in ModularCharacterComponent modularConfig,
            in LadderClimbStateVariables variables,
            in KinematicCharacterBody body,
            in LocalTransform localTransform,
            out float3 exitPosition)
        {
            exitPosition = default;

            float3 up = math.normalizesafe(body.GroundingUp, new float3(0f, 1f, 0f));
            float3 forward = math.normalizesafe(
                MathUtilities.ProjectOnPlane(-variables.SurfaceNormal, up),
                MathUtilities.GetForwardFromRotation(localTransform.Rotation));

            if (!TryDetectClimbableSurface(
                    entity,
                    in physicsWorld,
                    in physicsCollider,
                    in config,
                    in modularConfig,
                    localTransform.Position + variables.ClimbDirection * 0.35f,
                    localTransform.Rotation,
                    localTransform.Scale,
                    out _))
            {
                float3 probePosition = localTransform.Position +
                                       variables.ClimbDirection * 0.35f +
                                       forward * config.TopExitForwardOffset;
                exitPosition = probePosition;
                return true;
            }

            return false;
        }

        static bool TryFindClosestClimbableHit(
            in PhysicsWorld physicsWorld,
            Entity selfEntity,
            in PhysicsCollider physicsCollider,
            CustomPhysicsBodyTags climbableTag,
            float3 position,
            quaternion rotation,
            float scale,
            float maxDistance,
            out RaycastHit closestClimbableHit)
        {
            closestClimbableHit = default;
            closestClimbableHit.Fraction = float.MaxValue;

            float3 forward = MathUtilities.GetForwardFromRotation(rotation);
            float3 right = math.normalizesafe(math.cross(new float3(0f, 1f, 0f), forward), new float3(1f, 0f, 0f));
            float3 up = new float3(0f, 1f, 0f);

            float3[] directions =
            {
                forward,
                -forward,
                right,
                -right,
                math.normalizesafe(forward + up, forward),
                math.normalizesafe(-forward + up, -forward),
            };

            for (int i = 0; i < directions.Length; i++)
            {
                if (!TryRaycastClimbable(
                        in physicsWorld,
                        selfEntity,
                        in physicsCollider,
                        climbableTag,
                        position,
                        directions[i],
                        maxDistance,
                        out RaycastHit hit))
                {
                    continue;
                }

                if (hit.Fraction < closestClimbableHit.Fraction)
                {
                    closestClimbableHit = hit;
                }
            }

            return closestClimbableHit.Fraction < float.MaxValue;
        }

        static bool TryRaycastClimbable(
            in PhysicsWorld physicsWorld,
            Entity selfEntity,
            in PhysicsCollider physicsCollider,
            CustomPhysicsBodyTags climbableTag,
            float3 start,
            float3 direction,
            float maxDistance,
            out RaycastHit hit)
        {
            hit = default;

            unsafe
            {
                if (physicsCollider.ColliderPtr == null)
                {
                    return false;
                }

                CollisionFilter filter = physicsCollider.ColliderPtr->GetCollisionFilter();
                var rayInput = new RaycastInput
                {
                    Start = start,
                    End = start + math.normalizesafe(direction) * maxDistance,
                    Filter = filter,
                };

                if (!physicsWorld.CastRay(rayInput, out hit))
                {
                    return false;
                }

                if (hit.Entity == selfEntity)
                {
                    return false;
                }

                if ((physicsWorld.Bodies[hit.RigidBodyIndex].CustomTags & climbableTag.Value) == 0)
                {
                    return false;
                }

                float3 faceNormal = hit.SurfaceNormal;
                if (math.dot(faceNormal, hit.SurfaceNormal) > DotProductSimilarityEpsilon)
                {
                    return hit.Fraction > 0f;
                }

                return false;
            }
        }

        static float GetCapsuleRadius(in PhysicsCollider physicsCollider, float scale)
        {
            unsafe
            {
                if (!physicsCollider.Value.IsCreated || physicsCollider.ColliderPtr == null)
                {
                    return 0.35f * scale;
                }

                if (physicsCollider.ColliderPtr->Type == ColliderType.Capsule)
                {
                    var capsule = (CapsuleCollider*)physicsCollider.ColliderPtr;
                    return capsule->Radius * scale;
                }
            }

            return 0.35f * scale;
        }

        static void SetKinematicClimbMode(ref KinematicCharacterProperties properties, bool active)
        {
            if (active)
            {
                properties.EvaluateGrounding = false;
                properties.DetectMovementCollisions = false;
                properties.DecollideFromOverlaps = false;
            }
            else
            {
                properties.EvaluateGrounding = true;
                properties.DetectMovementCollisions = true;
                properties.DecollideFromOverlaps = true;
            }
        }
    }
}
