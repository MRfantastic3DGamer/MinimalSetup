using AI.AIRuntimeDataModels;
using Character.ModularStates;
using Unity.CharacterController;
using Unity.Collections;
using Unity.Entities;

namespace Character.Movement
{
    /// <summary>
    /// Optional per-state variable lookups used when packing <see cref="MovementStateResultData"/>.
    /// </summary>
    public struct MovementStateQueryLookups
    {
        [ReadOnly] public ComponentLookup<IdleStateVariables> IdleVariables;
        [ReadOnly] public ComponentLookup<GroundedStateVariables> GroundedVariables;
        [ReadOnly] public ComponentLookup<JumpStateVariables> JumpVariables;
        [ReadOnly] public ComponentLookup<FallStateVariables> FallVariables;
        [ReadOnly] public ComponentLookup<CrouchStateVariables> CrouchVariables;
        [ReadOnly] public ComponentLookup<JumpingMovementStateVariables> JumpingMovementVariables;
        [ReadOnly] public ComponentLookup<LedgeClimbStateVariables> LedgeClimbVariables;
        [ReadOnly] public ComponentLookup<LadderClimbStateVariables> LadderClimbVariables;
        [ReadOnly] public ComponentLookup<KinematicCharacterBody> CharacterBody;
    }
}