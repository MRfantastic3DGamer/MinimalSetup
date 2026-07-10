using AI.AIRuntimeDataModels;
using Character.ModularStates;
using Character.Ragdoll;
using Unity.CharacterController;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Character.Movement
{
    public static class HumanoidMovementBakeUtility
    {
        public static BlobAssetReference<CharacterDataBlob> BuildMovementOnlyCharacterDataBlob(
            HumanoidMovementDesign humanoidDesign,
            bool bakeModularStates)
        {
            var builder = new BlobBuilder(Allocator.Temp);
            try
            {
                ref CharacterDataBlob root = ref builder.ConstructRoot<CharacterDataBlob>();

                var resolvedMovementSystem = bakeModularStates
                    ? CharacterMovementSystemType.Humanoid
                    : CharacterMovementSystemType.None;

                root.Movement = new CharacterMovementBlob
                {
                    SystemType = resolvedMovementSystem,
                    Humanoid = resolvedMovementSystem == CharacterMovementSystemType.Humanoid
                        ? HumanoidMovementDesignBake.ToBlob(humanoidDesign)
                        : default,
                    Slime = default,
                };

                builder.Allocate(ref root.QueryDefinitions, 0);
                builder.Allocate(ref root.BeliefSelections, 0);
                builder.Allocate(ref root.Actionables, 0);
                builder.Allocate(ref root.ProvidedBeliefs, 0);
                builder.Allocate(ref root.RequiredBeliefs, 0);
                builder.Allocate(ref root.ActuatorMappings, 0);
                builder.Allocate(ref root.EventTriggers, 0);
                builder.Allocate(ref root.VoiceActions, 0);

                return builder.CreateBlobAssetReference<CharacterDataBlob>(Allocator.Persistent);
            }
            finally
            {
                builder.Dispose();
            }
        }

        public static void BakeHumanoidCharacterStates(
            IBaker baker,
            MonoBehaviour authoring,
            HumanoidMovementDesign design)
        {
            if (design == null)
            {
                design = new HumanoidMovementDesign();
            }

            var entity = baker.GetEntity(authoring, TransformUsageFlags.Dynamic);
            KinematicCharacterUtilities.BakeCharacter(baker, authoring.gameObject, design.CharacterProperties);
            baker.AddComponent<HumanoidMovementTag>(entity);
            baker.AddComponent(entity, new CharacterInput { Movement = float3.zero });
            baker.AddComponent(entity, new ExternalCharacterForces
            {
                TotalForce = design.InitialExternalForce,
                TotalImpulse = design.InitialExternalImpulse
            });
            baker.AddComponent(entity, new CurrentStateComponent
            {
                CurrentState = CharacterState.Idle,
                PreviousState = CharacterState.None,
                TimeInState = 0f,
                JumpBufferTimer = 0f
            });
            baker.AddComponent(entity, new IdleStateVariables());
            baker.AddComponent(entity, new GroundedStateVariables());
            baker.AddComponent(entity, new JumpStateVariables());
            baker.AddComponent(entity, new FallStateVariables());
            baker.AddComponent(entity, new CrouchStateVariables());
            baker.AddComponent(entity, new LedgeClimbStateVariables());
            baker.AddComponent(entity, new LadderClimbStateVariables());
            baker.AddComponent(entity, new RagdollStateVariables());
            baker.AddComponent<RagdollingTag>(entity);
            baker.SetComponentEnabled<RagdollingTag>(entity, false);
        }
    }
}
