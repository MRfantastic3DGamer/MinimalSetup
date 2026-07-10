using AI.AIRuntimeDataModels;
using Character.ModularStates;
using Character.Ragdoll;
using Unity.CharacterController;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Character.Movement
{
    public static class HumanoidMovementLogic
    {
        public static void Update(
            Entity entity,
            ref HumanoidMovementBlob config,
            ref HumanoidMovementExecutionContext ctx,
            ref CurrentStateComponent currentState,
            in CharacterInput input,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform)
        {
            CharacterState nextState = currentState.CurrentState;
            CharacterState oldState = currentState.CurrentState;

            currentState.TimeInState += ctx.DeltaTime;

            ExternalCharacterForces externalForces = default;
            if (ctx.ExternalForcesLookup.HasComponent(entity))
            {
                externalForces = ctx.ExternalForcesLookup[entity];
            }

            nextState = EvaluateTransition(
                entity,
                ref ctx,
                in config,
                currentState.CurrentState,
                in input,
                in currentState,
                in body,
                ref localTransform,
                HumanoidAvailableStates.All);

            if (nextState != oldState)
            {
                ExitState(entity, ref ctx, oldState);
                currentState.PreviousState = oldState;
                currentState.CurrentState = nextState;
                currentState.TimeInState = 0f;
                EnterState(entity, ref ctx, ref config, nextState, ref currentState, ref body, ref localTransform);
            }

            UpdatePhysics(entity, ref ctx, ref config, currentState.CurrentState, ctx.DeltaTime, in input, externalForces, ref body, ref localTransform);
        }

        static CharacterState EvaluateTransition(
            Entity entity,
            ref HumanoidMovementExecutionContext ctx,
            in HumanoidMovementBlob config,
            CharacterState current,
            in CharacterInput input,
            in CurrentStateComponent currentState,
            in KinematicCharacterBody body,
            ref LocalTransform localTransform,
            in AvailableStatesComponent available)
        {
            bool ragdollTagEnabled = ctx.RagdollingTagLookup.HasComponent(entity) &&
                                       ctx.RagdollingTagLookup.IsComponentEnabled(entity);
            RagdollRuntimeState ragdollRuntime = default;
            if (ctx.RagdollRuntimeLookup.HasComponent(entity))
            {
                ragdollRuntime = ctx.RagdollRuntimeLookup[entity];
            }

            if (ragdollTagEnabled && available.HasRagdolling)
            {
                return CharacterState.Ragdolling;
            }

            if (current == CharacterState.Ragdolling)
            {
                if (ctx.RagdollVariablesLookup.HasComponent(entity))
                {
                    return RagdollStateFunctions.EvaluateTransitions(
                        available,
                        config.RagdollConfig,
                        ctx.RagdollVariablesLookup[entity],
                        ragdollRuntime,
                        ragdollTagEnabled);
                }
            }

            if (current != CharacterState.LedgeClimb && current != CharacterState.LadderClimb)
            {
                if (TryTransitionToLadderClimb(
                        entity,
                        ref ctx,
                        in config,
                        current,
                        in input,
                        in body,
                        in localTransform,
                        in available,
                        out CharacterState ladderTransition))
                {
                    return ladderTransition;
                }

                if (TryTransitionToLedgeClimb(
                        entity,
                        ref ctx,
                        in config,
                        current,
                        in input,
                        in body,
                        in localTransform,
                        in available,
                        out CharacterState ledgeTransition))
                {
                    return ledgeTransition;
                }
            }

            switch (current)
            {
                case CharacterState.Idle:
                    if (ctx.IdleVariablesLookup.HasComponent(entity))
                    {
                        return IdleStateFunctions.EvaluateTransitions(
                            available,
                            config.IdleConfig,
                            ctx.IdleVariablesLookup[entity],
                            input,
                            currentState,
                            body);
                    }
                    break;

                case CharacterState.Grounded:
                    if (ctx.GroundedVariablesLookup.HasComponent(entity))
                    {
                        return GroundedStateFunctions.EvaluateTransitions(
                            available,
                            config.GroundedConfig,
                            ctx.GroundedVariablesLookup[entity],
                            input,
                            currentState,
                            body);
                    }
                    break;

                case CharacterState.Jump:
                    if (ctx.JumpVariablesLookup.HasComponent(entity))
                    {
                        return JumpStateFunctions.EvaluateTransitions(
                            available,
                            config.JumpConfig,
                            ctx.JumpVariablesLookup[entity],
                            input,
                            currentState,
                            body);
                    }
                    break;

                case CharacterState.Fall:
                    if (ctx.FallVariablesLookup.HasComponent(entity))
                    {
                        return FallStateFunctions.EvaluateTransitions(
                            available,
                            config.FallConfig,
                            ctx.FallVariablesLookup[entity],
                            input,
                            currentState,
                            body,
                            config.GroundedConfig,
                            config.RagdollConfig);
                    }
                    break;

                case CharacterState.Crouch:
                    if (ctx.CrouchVariablesLookup.HasComponent(entity))
                    {
                        return CrouchStateFunctions.EvaluateTransitions(
                            available,
                            config.CrouchConfig,
                            ctx.CrouchVariablesLookup[entity],
                            input,
                            currentState,
                            body);
                    }
                    break;

                case CharacterState.LedgeClimb:
                    if (ctx.LedgeClimbVariablesLookup.HasComponent(entity))
                    {
                        var ledgeVariables = ctx.LedgeClimbVariablesLookup[entity];
                        var ledgeNext = LedgeClimbStateFunctions.EvaluateTransitions(
                            entity,
                            ctx.PhysicsWorld,
                            ctx.PhysicsColliderLookup[entity],
                            config.LedgeClimbConfig,
                            config.ModularCharacterConfig,
                            input,
                            ref ledgeVariables,
                            in body,
                            in localTransform,
                            GetMaxGroundedSlopeDotProduct(entity, ref ctx));
                        ctx.LedgeClimbVariablesLookup[entity] = ledgeVariables;
                        return ledgeNext;
                    }
                    break;

                case CharacterState.LadderClimb:
                    if (ctx.LadderClimbVariablesLookup.HasComponent(entity))
                    {
                        var ladderVariables = ctx.LadderClimbVariablesLookup[entity];
                        var ladderNext = LadderClimbStateFunctions.EvaluateTransitions(
                            entity,
                            ctx.PhysicsWorld,
                            ctx.PhysicsColliderLookup[entity],
                            config.LadderClimbConfig,
                            config.ModularCharacterConfig,
                            input,
                            ref ladderVariables,
                            in body,
                            in localTransform);
                        ctx.LadderClimbVariablesLookup[entity] = ladderVariables;
                        return ladderNext;
                    }
                    break;
            }

            return current;
        }

        static float GetMaxGroundedSlopeDotProduct(Entity entity, ref HumanoidMovementExecutionContext ctx)
        {
            if (ctx.CharacterPropertiesLookup.HasComponent(entity))
            {
                return ctx.CharacterPropertiesLookup[entity].MaxGroundedSlopeDotProduct;
            }

            return 0.5f;
        }

        static bool TryTransitionToLadderClimb(
            Entity entity,
            ref HumanoidMovementExecutionContext ctx,
            in HumanoidMovementBlob config,
            CharacterState current,
            in CharacterInput input,
            in KinematicCharacterBody body,
            in LocalTransform localTransform,
            in AvailableStatesComponent available,
            out CharacterState nextState)
        {
            nextState = current;

            if (!available.HasLadderClimb ||
                config.ModularCharacterConfig.ClimbableTag.Value == 0)
            {
                return false;
            }

            bool fromGroundedStates = current == CharacterState.Idle || current == CharacterState.Grounded;
            bool fromAir = current == CharacterState.Fall || current == CharacterState.Jump;
            if (!fromGroundedStates && !fromAir)
            {
                return false;
            }

            if (!ctx.HasPhysicsWorld ||
                !ctx.LadderClimbVariablesLookup.HasComponent(entity) ||
                !ctx.PhysicsColliderLookup.HasComponent(entity))
            {
                return false;
            }

            bool jumpEntry = input.Jump && fromGroundedStates;
            bool moveEntry = fromGroundedStates && math.lengthsq(new float2(input.Movement.x, input.Movement.z)) > 0.01f;
            bool airEntry = fromAir && !body.IsGrounded && body.RelativeVelocity.y <= 0.5f;
            if (!jumpEntry && !moveEntry && !airEntry)
            {
                return false;
            }

            var variables = ctx.LadderClimbVariablesLookup[entity];
            if (LadderClimbStateFunctions.TryBeginLadderClimb(
                    entity,
                    in ctx.PhysicsWorld,
                    ctx.PhysicsColliderLookup[entity],
                    config.LadderClimbConfig,
                    config.ModularCharacterConfig,
                    ref variables,
                    localTransform.Position,
                    localTransform.Rotation,
                    localTransform.Scale))
            {
                ctx.LadderClimbVariablesLookup[entity] = variables;
                nextState = CharacterState.LadderClimb;
                return true;
            }

            return false;
        }

        static bool TryTransitionToLedgeClimb(
            Entity entity,
            ref HumanoidMovementExecutionContext ctx,
            in HumanoidMovementBlob config,
            CharacterState current,
            in CharacterInput input,
            in KinematicCharacterBody body,
            in LocalTransform localTransform,
            in AvailableStatesComponent available,
            out CharacterState nextState)
        {
            nextState = current;

            if (!available.HasLedgeClimb)
            {
                return false;
            }

            bool fromGroundedStates = current == CharacterState.Idle || current == CharacterState.Grounded;
            bool fromAir = current == CharacterState.Fall || current == CharacterState.Jump;
            if (!fromGroundedStates && !fromAir)
            {
                return false;
            }

            if (!ctx.HasPhysicsWorld ||
                !ctx.LedgeClimbVariablesLookup.HasComponent(entity) ||
                !ctx.PhysicsColliderLookup.HasComponent(entity))
            {
                return false;
            }

            var existingVariables = ctx.LedgeClimbVariablesLookup[entity];
            if (existingVariables.LedgeGrabBlockTimer > 0f)
            {
                return false;
            }

            bool jumpEntry = input.Jump && fromGroundedStates;
            bool walkOffEntry = fromGroundedStates && !body.IsGrounded &&
                                math.lengthsq(new float2(input.Movement.x, input.Movement.z)) > 0.01f;
            bool airGrabEntry = fromAir && !body.IsGrounded &&
                                (body.RelativeVelocity.y <= 0.5f || input.Jump);
            if (!jumpEntry && !walkOffEntry && !airGrabEntry)
            {
                return false;
            }

            float maxGroundedSlopeAngle = GetMaxGroundedSlopeDotProduct(entity, ref ctx);

            var variables = ctx.LedgeClimbVariablesLookup[entity];
            bool skipApproach = walkOffEntry || airGrabEntry;
            if (LedgeClimbStateFunctions.TryDetectLedge(
                    entity,
                    in ctx.PhysicsWorld,
                    ctx.PhysicsColliderLookup[entity],
                    config.LedgeClimbConfig,
                    config.ModularCharacterConfig,
                    in body,
                    in localTransform,
                    ref variables,
                    skipApproach,
                    maxGroundedSlopeAngle))
            {
                ctx.LedgeClimbVariablesLookup[entity] = variables;
                nextState = CharacterState.LedgeClimb;
                return true;
            }

            return false;
        }

        static void ExitState(Entity entity, ref HumanoidMovementExecutionContext ctx, CharacterState state)
        {
            switch (state)
            {
                case CharacterState.Idle:
                    if (ctx.IdleVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.IdleVariablesLookup[entity];
                        IdleStateFunctions.OnExit(ref v);
                        ctx.IdleVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Grounded:
                    if (ctx.GroundedVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.GroundedVariablesLookup[entity];
                        GroundedStateFunctions.OnExit(ref v);
                        ctx.GroundedVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Jump:
                    if (ctx.JumpVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.JumpVariablesLookup[entity];
                        JumpStateFunctions.OnExit(ref v);
                        ctx.JumpVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Fall:
                    if (ctx.FallVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.FallVariablesLookup[entity];
                        FallStateFunctions.OnExit(ref v);
                        ctx.FallVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Crouch:
                    if (ctx.CrouchVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.CrouchVariablesLookup[entity];
                        CrouchStateFunctions.OnExit(ref v);
                        ctx.CrouchVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.LedgeClimb:
                    if (ctx.LedgeClimbVariablesLookup.HasComponent(entity) &&
                        ctx.CharacterPropertiesLookup.HasComponent(entity))
                    {
                        var v = ctx.LedgeClimbVariablesLookup[entity];
                        var props = ctx.CharacterPropertiesLookup[entity];
                        LedgeClimbStateFunctions.OnExit(ref v, ref props);
                        ctx.LedgeClimbVariablesLookup[entity] = v;
                        ctx.CharacterPropertiesLookup[entity] = props;
                    }
                    break;

                case CharacterState.LadderClimb:
                    if (ctx.LadderClimbVariablesLookup.HasComponent(entity) &&
                        ctx.CharacterPropertiesLookup.HasComponent(entity))
                    {
                        var v = ctx.LadderClimbVariablesLookup[entity];
                        var props = ctx.CharacterPropertiesLookup[entity];
                        LadderClimbStateFunctions.OnExit(ref v, ref props);
                        ctx.LadderClimbVariablesLookup[entity] = v;
                        ctx.CharacterPropertiesLookup[entity] = props;
                    }
                    break;

                case CharacterState.Ragdolling:
                    if (ctx.RagdollVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.RagdollVariablesLookup[entity];
                        RagdollStateFunctions.OnExit(ref v);
                        ctx.RagdollVariablesLookup[entity] = v;
                    }
                    break;
            }
        }

        static void EnterState(
            Entity entity,
            ref HumanoidMovementExecutionContext ctx,
            ref HumanoidMovementBlob config,
            CharacterState state,
            ref CurrentStateComponent currentState,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform)
        {
            switch (state)
            {
                case CharacterState.Idle:
                    if (ctx.IdleVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.IdleVariablesLookup[entity];
                        IdleStateFunctions.OnEnter(ref v, ref currentState, ref body);
                        ctx.IdleVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Grounded:
                    if (ctx.GroundedVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.GroundedVariablesLookup[entity];
                        GroundedStateFunctions.OnEnter(ref v, ref currentState, ref body);
                        ctx.GroundedVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Jump:
                    if (ctx.JumpVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.JumpVariablesLookup[entity];
                        JumpStateFunctions.OnEnter(ref v, ref currentState, ref body, config.JumpConfig);
                        ctx.JumpVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Fall:
                    if (ctx.FallVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.FallVariablesLookup[entity];
                        var ledgeClimbV = ctx.LedgeClimbVariablesLookup[entity];
                        var ladderClimbV = ctx.LadderClimbVariablesLookup[entity];
                        FallStateFunctions.OnEnter(ref v, ref currentState, ref body, ref ledgeClimbV, ref ladderClimbV);
                        ctx.FallVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Crouch:
                    if (ctx.CrouchVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.CrouchVariablesLookup[entity];
                        CrouchStateFunctions.OnEnter(ref v, ref currentState, ref body);
                        ctx.CrouchVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.LedgeClimb:
                    if (ctx.LedgeClimbVariablesLookup.HasComponent(entity) &&
                        ctx.CharacterPropertiesLookup.HasComponent(entity))
                    {
                        var v = ctx.LedgeClimbVariablesLookup[entity];
                        var props = ctx.CharacterPropertiesLookup[entity];
                        LedgeClimbStateFunctions.OnEnter(ref v, ref body, ref props, ref localTransform);
                        ctx.LedgeClimbVariablesLookup[entity] = v;
                        ctx.CharacterPropertiesLookup[entity] = props;
                    }
                    break;

                case CharacterState.LadderClimb:
                    if (ctx.LadderClimbVariablesLookup.HasComponent(entity) &&
                        ctx.CharacterPropertiesLookup.HasComponent(entity))
                    {
                        var v = ctx.LadderClimbVariablesLookup[entity];
                        var props = ctx.CharacterPropertiesLookup[entity];
                        LadderClimbStateFunctions.OnEnter(ref v, ref body, ref props);
                        ctx.LadderClimbVariablesLookup[entity] = v;
                        ctx.CharacterPropertiesLookup[entity] = props;
                    }
                    break;

                case CharacterState.Ragdolling:
                    if (ctx.RagdollVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.RagdollVariablesLookup[entity];
                        RagdollStateFunctions.OnEnter(ref v, ref currentState, ref body);
                        ctx.RagdollVariablesLookup[entity] = v;
                    }

                    if (ctx.RagdollingTagLookup.HasComponent(entity))
                    {
                        ctx.RagdollingTagLookup.SetComponentEnabled(entity, true);
                    }
                    break;
            }
        }

        static void UpdatePhysics(
            Entity entity,
            ref HumanoidMovementExecutionContext ctx,
            ref HumanoidMovementBlob config,
            CharacterState state,
            float deltaTime,
            in CharacterInput input,
            in ExternalCharacterForces externalForces,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform)
        {
            switch (state)
            {
                case CharacterState.Idle:
                    if (ctx.IdleVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.IdleVariablesLookup[entity];
                        IdleStateFunctions.OnPhysicsUpdate(deltaTime, config.IdleConfig, ref v, input, externalForces, ref body, ref localTransform);
                        ctx.IdleVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Grounded:
                    if (ctx.GroundedVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.GroundedVariablesLookup[entity];
                        GroundedStateFunctions.OnPhysicsUpdate(deltaTime, config.GroundedConfig, ref v, input, externalForces, ref body, ref localTransform);
                        ctx.GroundedVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Jump:
                    if (ctx.JumpVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.JumpVariablesLookup[entity];
                        JumpStateFunctions.OnPhysicsUpdate(deltaTime, config.JumpConfig, ref v, input, externalForces, ref body);
                        ctx.JumpVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Fall:
                    if (ctx.FallVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.FallVariablesLookup[entity];
                        FallStateFunctions.OnPhysicsUpdate(deltaTime, config.FallConfig, ref v, input, externalForces, ref body);
                        ctx.FallVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Crouch:
                    if (ctx.CrouchVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.CrouchVariablesLookup[entity];
                        CrouchStateFunctions.OnPhysicsUpdate(deltaTime, config.CrouchConfig, ref v, input, externalForces, ref body);
                        ctx.CrouchVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.LedgeClimb:
                    if (ctx.LedgeClimbVariablesLookup.HasComponent(entity) && ctx.HasPhysicsWorld)
                    {
                        var v = ctx.LedgeClimbVariablesLookup[entity];
                        LedgeClimbStateFunctions.OnPhysicsUpdate(
                            deltaTime,
                            entity,
                            ctx.PhysicsWorld,
                            ctx.PhysicsColliderLookup[entity],
                            config.LedgeClimbConfig,
                            config.ModularCharacterConfig,
                            input,
                            ref v,
                            ref body,
                            ref localTransform,
                            GetMaxGroundedSlopeDotProduct(entity, ref ctx));
                        ctx.LedgeClimbVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.LadderClimb:
                    if (ctx.LadderClimbVariablesLookup.HasComponent(entity) && ctx.HasPhysicsWorld)
                    {
                        var v = ctx.LadderClimbVariablesLookup[entity];
                        LadderClimbStateFunctions.OnPhysicsUpdate(
                            deltaTime,
                            entity,
                            ctx.PhysicsWorld,
                            ctx.PhysicsColliderLookup[entity],
                            config.LadderClimbConfig,
                            config.ModularCharacterConfig,
                            input,
                            ref v,
                            ref body,
                            ref localTransform);
                        ctx.LadderClimbVariablesLookup[entity] = v;
                    }
                    break;

                case CharacterState.Ragdolling:
                    RagdollStateFunctions.OnPhysicsUpdate(ref body);
                    break;
            }
        }

    }
}
