using AI.AIRuntimeDataModels;
using AI.Voice;
using Character.Movement;
using Unity.Entities;

namespace Character
{
    /// <summary>
    /// Immutable, baked AI/behavior configuration sourced from Character Design Graph.
    /// Profile identity data lives in <see cref="CharacterProfileBlob"/>.
    /// </summary>
    public struct CharacterDataBlob
    {
        public BlobArray<UtilityAIQuery> QueryDefinitions;
        public BlobArray<BeliefSelectionBufferElement> BeliefSelections;
        public BlobArray<ActionableBufferElement> Actionables;
        public BlobArray<ProvidedBeliefBufferElement> ProvidedBeliefs;
        public BlobArray<RequiredBeliefBufferElement> RequiredBeliefs;
        public BlobArray<ActuatorMappingElement> ActuatorMappings;
        public BlobArray<EventTriggerElement> EventTriggers;
        public BlobArray<VoiceActionBlob> VoiceActions;

        public CharacterMovementBlob Movement;
    }

    public struct CharacterMovementBlob
    {
        public CharacterMovementSystemType SystemType;
        public HumanoidMovementBlob Humanoid;
        public SlimeMovementBlob Slime;
    }

    public struct CharacterDataBlobReference : IComponentData
    {
        public BlobAssetReference<CharacterDataBlob> Blob;
    }
}
