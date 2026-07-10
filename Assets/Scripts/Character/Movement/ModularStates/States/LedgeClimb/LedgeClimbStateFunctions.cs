using AI.AIRuntimeDataModels;
using Unity.CharacterController;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Authoring;
using Unity.Transforms;

namespace Character.ModularStates
{
    public static class LedgeClimbStateFunctions
    {
        const float LedgeProbingToleranceOffset = 0.04f;
        const float ForwardProbeStartOffset = 0.1f;
        const float WallStickOffset = 0.02f;
        const float DefaultMaxGroundedSlopeDotProduct = 0.5f;

        public static LedgeProbeResult ProbeLedge(
            Entity entity,
            in PhysicsWorld physicsWorld,
            in PhysicsCollider physicsCollider,
            in LedgeClimbStateConfig config,
            in ModularCharacterComponent modularConfig,
            in KinematicCharacterBody body,
            float3 probePosition,
            quaternion probeRotation,
            float scale,
            float maxGroundedSlopeDotProduct = DefaultMaxGroundedSlopeDotProduct)
        {
            var result = new LedgeProbeResult
            {
                LedgeMinHeight = config.LedgeMinHeight,
                LedgeMaxHeight = config.LedgeMaxHeight,
            };

            if (!physicsCollider.Value.IsCreated)
            {
                return result;
            }

            result.HasCollider = true;

            float3 up = math.normalizesafe(body.GroundingUp, new float3(0f, 1f, 0f));
            float3 forward = MathUtilities.GetForwardFromRotation(probeRotation);
            forward.y = 0f;
            forward = math.normalizesafe(forward, new float3(0f, 0f, 1f));
            float3 right = math.normalizesafe(math.cross(up, forward), new float3(1f, 0f, 0f));

            float waistHeight = modularConfig.WaistHeight;
            float3 waistPos = probePosition + up * waistHeight;

            CollisionFilter collisionFilter;
            unsafe
            {
                if (physicsCollider.ColliderPtr == null)
                {
                    return result;
                }

                collisionFilter = physicsCollider.ColliderPtr->GetCollisionFilter();
            }

            result.ForwardRayStart = waistPos + forward * ForwardProbeStartOffset;
            result.ForwardRayEnd = waistPos + forward * config.LedgeForwardDistance;

            if (!TryRaycast(
                    physicsWorld,
                    entity,
                    collisionFilter,
                    modularConfig.LedgeCategory,
                    result.ForwardRayStart,
                    result.ForwardRayEnd,
                    out RaycastHit forwardHit))
            {
                return result;
            }

            result.ForwardRayHit = true;
            result.ForwardHitPosition = forwardHit.Position;
            result.ForwardHitNormal = forwardHit.SurfaceNormal;

            float3 wallNormal = forwardHit.SurfaceNormal;
            float3 faceDirection = math.normalizesafe(MathUtilities.ProjectOnPlane(-wallNormal, up), forward);
            result.FaceDirection = faceDirection;
            result.FaceDirectionValid = math.dot(forward, faceDirection) >= 0.25f;

            if (!result.FaceDirectionValid)
            {
                return result;
            }

            float3 stepDirection = faceDirection;

            if (!TryFindLedgeSurface(
                    physicsWorld,
                    entity,
                    collisionFilter,
                    modularConfig.LedgeCategory,
                    waistPos,
                    forwardHit.Position,
                    right,
                    up,
                    config,
                    probePosition.y,
                    out float3 surfaceHitPosition,
                    out float3 surfaceHitNormal))
            {
                return result;
            }

            result.SurfaceRayHit = true;
            result.SurfaceHitPosition = surfaceHitPosition;
            result.SurfaceHitNormal = surfaceHitNormal;

            float surfaceY = surfaceHitPosition.y;
            result.HeightAboveFeet = surfaceY - probePosition.y;
            result.HeightInRange = result.HeightAboveFeet >= config.LedgeMinHeight &&
                                   result.HeightAboveFeet <= config.LedgeMaxHeight;

            if (!result.HeightInRange)
            {
                return result;
            }

            result.LedgeEdge = surfaceHitPosition;
            result.WallContactPoint = result.LedgeEdge - up * waistHeight;
            result.SurfaceFootPoint = result.LedgeEdge;
            result.StandPoint = result.SurfaceFootPoint + stepDirection * config.StandForwardOffset;
            result.LedgeDirection = math.normalizesafe(
                math.cross(surfaceHitNormal, wallNormal),
                math.cross(up, forward));

            result.StandPointObstructed = IsStandPointObstructed(
                physicsWorld,
                entity,
                physicsCollider,
                in config,
                up,
                probeRotation,
                scale,
                maxGroundedSlopeDotProduct,
                result.StandPoint,
                out result.StandObstructionCastStart,
                out result.StandObstructionCastEnd,
                out result.StandObstructionBlockingHit,
                out result.StandObstructionBlockingHitNormal);

            if (result.StandPointObstructed)
            {
                return result;
            }

            result.Success = true;
            return result;
        }

        public static bool TryDetectLedge(
            Entity entity,
            in PhysicsWorld physicsWorld,
            in PhysicsCollider physicsCollider,
            in LedgeClimbStateConfig config,
            in ModularCharacterComponent modularConfig,
            in KinematicCharacterBody body,
            in LocalTransform localTransform,
            ref LedgeClimbStateVariables variables,
            bool skipApproach,
            float maxGroundedSlopeDotProduct = DefaultMaxGroundedSlopeDotProduct)
        {
            LedgeProbeResult result = ProbeLedge(
                entity,
                in physicsWorld,
                in physicsCollider,
                in config,
                in modularConfig,
                in body,
                localTransform.Position,
                localTransform.Rotation,
                localTransform.Scale,
                maxGroundedSlopeDotProduct);

            if (!result.Success)
            {
                return false;
            }

            ApplyProbeResult(ref variables, in result, localTransform.Position, skipApproach);
            return true;
        }

        public static void OnEnter(
            ref LedgeClimbStateVariables variables,
            ref KinematicCharacterBody body,
            ref KinematicCharacterProperties characterProperties,
            ref LocalTransform localTransform)
        {
            body.RelativeVelocity = float3.zero;
            body.IsGrounded = false;
            SetKinematicClimbMode(ref characterProperties, true);
            variables.PhaseTimer = 0f;
            variables.MustExitLedge = false;
            variables.PreviousJumpHeld = false;

            float3 up = math.normalizesafe(body.GroundingUp, new float3(0f, 1f, 0f));
            localTransform.Rotation = quaternion.LookRotationSafe(variables.Forward, up);

            if (variables.Phase == LedgeClimbPhase.Hang)
            {
                localTransform.Position = variables.WallContactPoint;
            }
        }

        public static void OnExit(
            ref LedgeClimbStateVariables variables,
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
            in LedgeClimbStateConfig config,
            in ModularCharacterComponent modularConfig,
            in CharacterInput input,
            ref LedgeClimbStateVariables variables,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform,
            float maxGroundedSlopeDotProduct = DefaultMaxGroundedSlopeDotProduct)
        {
            body.RelativeVelocity = float3.zero;
            body.IsGrounded = false;

            if (variables.LedgeGrabBlockTimer > 0f)
            {
                variables.LedgeGrabBlockTimer = math.max(0f, variables.LedgeGrabBlockTimer - deltaTime);
            }

            float3 up = math.normalizesafe(body.GroundingUp, new float3(0f, 1f, 0f));
            quaternion targetRotation = quaternion.LookRotationSafe(variables.Forward, up);
            localTransform.Rotation = math.slerp(
                localTransform.Rotation,
                targetRotation,
                MathUtilities.GetSharpnessInterpolant(config.LedgeRotationSharpness, deltaTime));

            switch (variables.Phase)
            {
                case LedgeClimbPhase.Approach:
                    UpdateApproachPhase(deltaTime, in config, ref variables, ref localTransform);
                    break;

                case LedgeClimbPhase.Hang:
                    UpdateHangPhase(
                        deltaTime,
                        entity,
                        in physicsWorld,
                        in physicsCollider,
                        in config,
                        in modularConfig,
                        in input,
                        ref variables,
                        in body,
                        ref localTransform,
                        maxGroundedSlopeDotProduct);
                    break;

                default:
                    UpdateMantlePhase(deltaTime, in config, ref variables, ref localTransform);
                    break;
            }
        }

        public static CharacterState EvaluateTransitions(
            Entity entity,
            in PhysicsWorld physicsWorld,
            in PhysicsCollider physicsCollider,
            in LedgeClimbStateConfig config,
            in ModularCharacterComponent modularConfig,
            in CharacterInput input,
            ref LedgeClimbStateVariables variables,
            in KinematicCharacterBody body,
            in LocalTransform localTransform,
            float maxGroundedSlopeDotProduct = DefaultMaxGroundedSlopeDotProduct)
        {
            bool jumpPressed = input.Jump && !variables.PreviousJumpHeld;
            variables.PreviousJumpHeld = input.Jump;

            if (variables.Phase == LedgeClimbPhase.Hang)
            {
                if (input.Crouch)
                {
                    variables.LedgeGrabBlockTimer = config.LedgeGrabBlockDuration;
                    variables.IsDropping = true;
                    return CharacterState.Fall;
                }

                if (variables.MustExitLedge)
                {
                    return CharacterState.Fall;
                }

                if (jumpPressed)
                {
                    LedgeProbeResult mantleProbe = ProbeLedge(
                        entity,
                        in physicsWorld,
                        in physicsCollider,
                        in config,
                        in modularConfig,
                        in body,
                        localTransform.Position,
                        localTransform.Rotation,
                        localTransform.Scale,
                        maxGroundedSlopeDotProduct);

                    if (mantleProbe.Success && !mantleProbe.StandPointObstructed)
                    {
                        variables.Phase = LedgeClimbPhase.MantleRise;
                        variables.PhaseTimer = 0f;
                        variables.SurfaceFootPoint = mantleProbe.SurfaceFootPoint;
                        variables.StandPoint = mantleProbe.StandPoint;
                        return CharacterState.LedgeClimb;
                    }

                    variables.IsWallLeaping = true;
                    variables.LedgeGrabBlockTimer = config.LedgeGrabBlockDuration;
                    return CharacterState.Fall;
                }

                return CharacterState.LedgeClimb;
            }

            if (variables.Phase == LedgeClimbPhase.MantleStepForward &&
                variables.PhaseTimer >= config.StepForwardDuration)
            {
                return CharacterState.Grounded;
            }

            return CharacterState.LedgeClimb;
        }

        static void ApplyProbeResult(
            ref LedgeClimbStateVariables variables,
            in LedgeProbeResult result,
            float3 currentPosition,
            bool skipApproach)
        {
            variables.StartPosition = currentPosition;
            variables.WallContactPoint = result.WallContactPoint;
            variables.SurfaceFootPoint = result.SurfaceFootPoint;
            variables.StandPoint = result.StandPoint;
            variables.Forward = result.FaceDirection;
            variables.WallNormal = result.ForwardHitNormal;
            variables.SurfaceNormal = result.SurfaceHitNormal;
            variables.LedgeDirection = result.LedgeDirection;
            variables.Phase = skipApproach ? LedgeClimbPhase.Hang : LedgeClimbPhase.Approach;
            variables.PhaseTimer = 0f;
            variables.MustExitLedge = false;
        }

        static void UpdateApproachPhase(
            float deltaTime,
            in LedgeClimbStateConfig config,
            ref LedgeClimbStateVariables variables,
            ref LocalTransform localTransform)
        {
            variables.PhaseTimer += deltaTime;
            float duration = math.max(config.ApproachDuration, 1e-4f);
            float t = math.saturate(variables.PhaseTimer / duration);
            localTransform.Position = math.lerp(variables.StartPosition, variables.WallContactPoint, SmoothStep(t));

            if (variables.PhaseTimer >= duration)
            {
                localTransform.Position = variables.WallContactPoint;
                variables.Phase = LedgeClimbPhase.Hang;
                variables.PhaseTimer = 0f;
            }
        }

        static void UpdateHangPhase(
            float deltaTime,
            Entity entity,
            in PhysicsWorld physicsWorld,
            in PhysicsCollider physicsCollider,
            in LedgeClimbStateConfig config,
            in ModularCharacterComponent modularConfig,
            in CharacterInput input,
            ref LedgeClimbStateVariables variables,
            in KinematicCharacterBody body,
            ref LocalTransform localTransform,
            float maxGroundedSlopeDotProduct)
        {
            variables.MustExitLedge = false;

            LedgeProbeResult currentProbe = ProbeLedge(
                entity,
                in physicsWorld,
                in physicsCollider,
                in config,
                in modularConfig,
                in body,
                localTransform.Position,
                localTransform.Rotation,
                localTransform.Scale,
                maxGroundedSlopeDotProduct);

            if (!currentProbe.Success)
            {
                variables.MustExitLedge = true;
                return;
            }

            variables.WallContactPoint = currentProbe.WallContactPoint;
            variables.SurfaceFootPoint = currentProbe.SurfaceFootPoint;
            variables.StandPoint = currentProbe.StandPoint;
            variables.Forward = currentProbe.FaceDirection;
            variables.WallNormal = currentProbe.ForwardHitNormal;
            variables.SurfaceNormal = currentProbe.SurfaceHitNormal;
            variables.LedgeDirection = currentProbe.LedgeDirection;

            float3 up = math.normalizesafe(body.GroundingUp, new float3(0f, 1f, 0f));
            float3 characterForward = MathUtilities.GetForwardFromRotation(localTransform.Rotation);
            float forwardHitDistance = math.length(
                MathUtilities.ProjectOnPlane(currentProbe.ForwardHitPosition - localTransform.Position, up));
            localTransform.Position += characterForward * math.max(0f, forwardHitDistance - WallStickOffset);

            float3 moveInput = new float3(input.Movement.x, 0f, input.Movement.z);
            if (math.lengthsq(moveInput) > 0.0001f)
            {
                float3 ledgeDirection = variables.LedgeDirection;
                float3 moveOnLedge = math.projectsafe(moveInput, ledgeDirection);
                if (math.lengthsq(moveOnLedge) > 0.0001f)
                {
                    float3 targetPosition = localTransform.Position + moveOnLedge * config.LedgeMoveSpeed * deltaTime;
                    LedgeProbeResult afterMoveProbe = ProbeLedge(
                        entity,
                        in physicsWorld,
                        in physicsCollider,
                        in config,
                        in modularConfig,
                        in body,
                        targetPosition,
                        localTransform.Rotation,
                        localTransform.Scale,
                        maxGroundedSlopeDotProduct);

                    if (afterMoveProbe.Success)
                    {
                        localTransform.Position = afterMoveProbe.WallContactPoint;
                        variables.WallContactPoint = afterMoveProbe.WallContactPoint;
                        variables.SurfaceFootPoint = afterMoveProbe.SurfaceFootPoint;
                        variables.StandPoint = afterMoveProbe.StandPoint;
                        variables.Forward = afterMoveProbe.FaceDirection;
                        variables.WallNormal = afterMoveProbe.ForwardHitNormal;
                        variables.SurfaceNormal = afterMoveProbe.SurfaceHitNormal;
                        variables.LedgeDirection = afterMoveProbe.LedgeDirection;
                    }
                }
            }
        }

        static void UpdateMantlePhase(
            float deltaTime,
            in LedgeClimbStateConfig config,
            ref LedgeClimbStateVariables variables,
            ref LocalTransform localTransform)
        {
            variables.PhaseTimer += deltaTime;

            float3 phaseStart;
            float3 phaseEnd;
            float duration;

            if (variables.Phase == LedgeClimbPhase.MantleRise)
            {
                phaseStart = variables.WallContactPoint;
                phaseEnd = variables.SurfaceFootPoint;
                duration = math.max(config.RiseDuration, 1e-4f);
            }
            else
            {
                phaseStart = variables.SurfaceFootPoint;
                phaseEnd = variables.StandPoint;
                duration = math.max(config.StepForwardDuration, 1e-4f);
            }

            float t = math.saturate(variables.PhaseTimer / duration);
            localTransform.Position = math.lerp(phaseStart, phaseEnd, SmoothStep(t));

            if (variables.PhaseTimer >= duration)
            {
                localTransform.Position = phaseEnd;

                if (variables.Phase == LedgeClimbPhase.MantleRise)
                {
                    variables.Phase = LedgeClimbPhase.MantleStepForward;
                    variables.PhaseTimer = 0f;
                }
                else
                {
                    variables.PhaseTimer = duration;
                }
            }
        }

        static bool TryFindLedgeSurface(
            in PhysicsWorld physicsWorld,
            Entity selfEntity,
            CollisionFilter collisionFilter,
            PhysicsCategoryTags ledgeCategory,
            float3 waistPos,
            float3 forwardHitPosition,
            float3 right,
            float3 up,
            in LedgeClimbStateConfig config,
            float feetY,
            out float3 surfaceHitPosition,
            out float3 surfaceHitNormal)
        {
            surfaceHitPosition = default;
            surfaceHitNormal = default;

            float3 surfaceRayStart = forwardHitPosition + up * config.SurfaceProbingHeight;
            float surfaceRayLength = config.SurfaceProbingHeight + LedgeProbingToleranceOffset;
            float3 surfaceRayEnd = surfaceRayStart - up * surfaceRayLength;

            if (TryRaycast(
                    physicsWorld,
                    selfEntity,
                    collisionFilter,
                    ledgeCategory,
                    surfaceRayStart,
                    surfaceRayEnd,
                    out RaycastHit surfaceHit))
            {
                surfaceHitPosition = surfaceHit.Position;
                surfaceHitNormal = surfaceHit.SurfaceNormal;
                return true;
            }

            float3 rightStart = surfaceRayStart + right * config.LedgeSideProbingLength;
            if (TryRaycast(
                    physicsWorld,
                    selfEntity,
                    collisionFilter,
                    ledgeCategory,
                    rightStart,
                    rightStart - up * surfaceRayLength,
                    out surfaceHit))
            {
                surfaceHitPosition = surfaceHit.Position;
                surfaceHitNormal = surfaceHit.SurfaceNormal;
                return true;
            }

            float3 leftStart = surfaceRayStart - right * config.LedgeSideProbingLength;
            if (TryRaycast(
                    physicsWorld,
                    selfEntity,
                    collisionFilter,
                    ledgeCategory,
                    leftStart,
                    leftStart - up * surfaceRayLength,
                    out surfaceHit))
            {
                surfaceHitPosition = surfaceHit.Position;
                surfaceHitNormal = surfaceHit.SurfaceNormal;
                return true;
            }

            return false;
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

        static float SmoothStep(float t)
        {
            return t * t * (3f - 2f * t);
        }

        static bool IsUpwardFacingSupport(float3 normal, float3 up, float maxGroundedSlopeDotProduct)
        {
            return math.dot(normal, up) >= maxGroundedSlopeDotProduct;
        }

        static bool IsStandPointObstructed(
            in PhysicsWorld physicsWorld,
            Entity selfEntity,
            in PhysicsCollider physicsCollider,
            in LedgeClimbStateConfig config,
            float3 up,
            quaternion rotation,
            float scale,
            float maxGroundedSlopeDotProduct,
            float3 standPoint,
            out float3 castStart,
            out float3 castEnd,
            out bool blockingHit,
            out float3 blockingHitNormal)
        {
            castStart = standPoint + up * config.SurfaceProbingHeight;
            float castLength = config.SurfaceProbingHeight + LedgeProbingToleranceOffset;
            castEnd = castStart - up * castLength;
            blockingHit = false;
            blockingHitNormal = float3.zero;

            unsafe
            {
                if (physicsCollider.ColliderPtr == null)
                {
                    return true;
                }

                var input = new ColliderCastInput
                {
                    Collider = physicsCollider.ColliderPtr,
                    Start = castStart,
                    End = castEnd,
                    Orientation = rotation,
                    QueryColliderScale = scale,
                };

                var hits = new NativeList<ColliderCastHit>(Allocator.Temp);
                try
                {
                    if (!physicsWorld.CastCollider(input, ref hits))
                    {
                        return true;
                    }

                    bool foundFloorSupport = false;

                    for (int i = 0; i < hits.Length; i++)
                    {
                        ColliderCastHit hit = hits[i];

                        if (hit.Entity == selfEntity)
                        {
                            continue;
                        }

                        if (IsUpwardFacingSupport(hit.SurfaceNormal, up, maxGroundedSlopeDotProduct))
                        {
                            foundFloorSupport = true;
                            continue;
                        }

                        blockingHit = true;
                        blockingHitNormal = hit.SurfaceNormal;
                        return true;
                    }

                    return !foundFloorSupport;
                }
                finally
                {
                    hits.Dispose();
                }
            }
        }

        static bool TryRaycast(
            in PhysicsWorld physicsWorld,
            Entity selfEntity,
            CollisionFilter characterFilter,
            PhysicsCategoryTags ledgeCategory,
            float3 start,
            float3 end,
            out RaycastHit hit)
        {
            hit = default;

            if (ledgeCategory.Value == 0)
            {
                return false;
            }

            var rayInput = new RaycastInput
            {
                Start = start,
                End = end,
                Filter = new CollisionFilter
                {
                    BelongsTo = characterFilter.BelongsTo,
                    CollidesWith = ledgeCategory.Value,
                    GroupIndex = characterFilter.GroupIndex,
                },
            };

            if (!physicsWorld.CastRay(rayInput, out hit))
            {
                return false;
            }

            if (hit.Entity == selfEntity)
            {
                return false;
            }

            return hit.Fraction > 0f;
        }
    }
}
