using AI.AIRuntimeDataModels;
using Character.ModularStates;
using Unity.CharacterController;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Character.Movement
{
    public static class SlimeMovementLogic
    {
        public static void Update(
            Entity entity,
            ref SlimeMovementBlob config,
            ref SlimeMovementExecutionContext ctx,
            ref CurrentStateComponent currentState,
            in CharacterInput input,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform)
        {
            CharacterState oldState = currentState.CurrentState;
            currentState.TimeInState += ctx.DeltaTime;

            ExternalCharacterForces externalForces = default;
            if (ctx.ExternalForcesLookup.HasComponent(entity))
            {
                externalForces = ctx.ExternalForcesLookup[entity];
            }

            ctx.JumpingMovementEnterPhase = JumpingMovementPhase.Aiming;

            CharacterState nextState = EvaluateTransition(
                entity,
                ref ctx,
                in config,
                currentState.CurrentState,
                in input,
                in currentState,
                in body,
                SlimeAvailableStates.All);

            if (nextState != oldState)
            {
                ExitState(entity, ref ctx, oldState);
                currentState.PreviousState = oldState;
                currentState.CurrentState = nextState;
                currentState.TimeInState = 0f;
                EnterState(entity, ref ctx, ref config, nextState, ref currentState, ref body, ref localTransform, in input);
            }

            UpdateVariable(entity, ref ctx, currentState.CurrentState, ctx.DeltaTime);
            UpdatePhysics(
                entity,
                ref ctx,
                ref config,
                currentState.CurrentState,
                ctx.DeltaTime,
                in input,
                externalForces,
                ref body,
                ref localTransform);
        }

        static CharacterState EvaluateTransition(
            Entity entity,
            ref SlimeMovementExecutionContext ctx,
            in SlimeMovementBlob config,
            CharacterState current,
            in CharacterInput input,
            in CurrentStateComponent currentState,
            in KinematicCharacterBody body,
            in AvailableStatesComponent available)
        {
            switch (current)
            {
                case CharacterState.Idle:
                    if (!available.HasJumpingMovement)
                    {
                        break;
                    }

                    if (!body.IsGrounded)
                    {
                        ctx.JumpingMovementEnterPhase = JumpingMovementPhase.InAir;
                        return CharacterState.JumpingMovement;
                    }

                    if (math.lengthsq(input.Movement.xz) > config.JumpingMovementConfig.MovementInputThreshold)
                    {
                        ctx.JumpingMovementEnterPhase = JumpingMovementPhase.Aiming;
                        return CharacterState.JumpingMovement;
                    }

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

                case CharacterState.JumpingMovement:
                    if (ctx.JumpingMovementVariablesLookup.HasComponent(entity))
                    {
                        return JumpingMovementStateFunctions.EvaluateTransitions(
                            config.JumpingMovementConfig,
                            ctx.JumpingMovementVariablesLookup[entity],
                            body);
                    }

                    break;
            }

            return current;
        }

        static void ExitState(Entity entity, ref SlimeMovementExecutionContext ctx, CharacterState state)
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

                case CharacterState.JumpingMovement:
                    if (ctx.JumpingMovementVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.JumpingMovementVariablesLookup[entity];
                        JumpingMovementStateFunctions.OnExit(ref v);
                        ctx.JumpingMovementVariablesLookup[entity] = v;
                    }

                    break;
            }
        }

        static void EnterState(
            Entity entity,
            ref SlimeMovementExecutionContext ctx,
            ref SlimeMovementBlob config,
            CharacterState state,
            ref CurrentStateComponent currentState,
            ref KinematicCharacterBody body,
            ref LocalTransform localTransform,
            in CharacterInput input)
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

                case CharacterState.JumpingMovement:
                    if (ctx.JumpingMovementVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.JumpingMovementVariablesLookup[entity];
                        JumpingMovementStateFunctions.OnEnter(
                            ref v,
                            input,
                            config.JumpingMovementConfig,
                            ref body,
                            localTransform,
                            ctx.JumpingMovementEnterPhase);
                        ctx.JumpingMovementVariablesLookup[entity] = v;
                    }

                    break;
            }
        }

        static void UpdateVariable(Entity entity, ref SlimeMovementExecutionContext ctx, CharacterState state, float deltaTime)
        {
            switch (state)
            {
                case CharacterState.Idle:
                    if (ctx.IdleVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.IdleVariablesLookup[entity];
                        IdleStateFunctions.OnVariableUpdate(deltaTime, ref v);
                        ctx.IdleVariablesLookup[entity] = v;
                    }

                    break;

                case CharacterState.JumpingMovement:
                    if (ctx.JumpingMovementVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.JumpingMovementVariablesLookup[entity];
                        JumpingMovementStateFunctions.OnVariableUpdate(deltaTime, ref v);
                        ctx.JumpingMovementVariablesLookup[entity] = v;
                    }

                    break;
            }
        }

        static void UpdatePhysics(
            Entity entity,
            ref SlimeMovementExecutionContext ctx,
            ref SlimeMovementBlob config,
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
                        IdleStateFunctions.OnPhysicsUpdate(
                            deltaTime,
                            config.IdleConfig,
                            ref v,
                            input,
                            externalForces,
                            ref body,
                            ref localTransform);
                        ctx.IdleVariablesLookup[entity] = v;
                    }

                    break;

                case CharacterState.JumpingMovement:
                    if (ctx.JumpingMovementVariablesLookup.HasComponent(entity))
                    {
                        var v = ctx.JumpingMovementVariablesLookup[entity];
                        JumpingMovementStateFunctions.OnPhysicsUpdate(
                            deltaTime,
                            config.JumpingMovementConfig,
                            config.ModularCharacterConfig,
                            ref v,
                            input,
                            externalForces,
                            ref body,
                            ref localTransform);
                        ctx.JumpingMovementVariablesLookup[entity] = v;
                    }

                    break;
            }
        }
    }
}
