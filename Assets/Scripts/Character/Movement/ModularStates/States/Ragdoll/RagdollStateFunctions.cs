using AI.AIRuntimeDataModels;
using Character.Ragdoll;
using Unity.CharacterController;
using Unity.Mathematics;

namespace Character.ModularStates
{
    public static class RagdollStateFunctions
    {
        public static void OnEnter(
            ref RagdollStateVariables variables,
            ref CurrentStateComponent currentState,
            ref KinematicCharacterBody body)
        {
            variables.EnteredFromTag = 1;
            body.RelativeVelocity = float3.zero;
            currentState.TimeInState = 0f;
        }

        public static void OnExit(ref RagdollStateVariables variables)
        {
            variables.EnteredFromTag = 0;
        }

        public static void OnPhysicsUpdate(
            ref KinematicCharacterBody body)
        {
            body.RelativeVelocity = float3.zero;
        }

        public static CharacterState EvaluateTransitions(
            in AvailableStatesComponent available,
            in RagdollStateConfig config,
            in RagdollStateVariables variables,
            in RagdollRuntimeState ragdollRuntime,
            bool ragdollingTagEnabled)
        {
            if (!available.HasRagdolling)
            {
                return CharacterState.Idle;
            }

            if (ragdollingTagEnabled ||
                ragdollRuntime.Phase == RagdollPhase.Active ||
                ragdollRuntime.Phase == RagdollPhase.Recovering)
            {
                return CharacterState.Ragdolling;
            }

            return CharacterState.Idle;
        }
    }
}
