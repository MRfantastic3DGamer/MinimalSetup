using AI.AIRuntimeDataModels;
using Unity.Collections;
using Unity.Entities;

namespace Character
{
    public struct BeastManipulationOptionBlob
    {
        public BeastVariableStat Stat;
        public BeastStatModifyMode Mode;
        public float Value;
        public int LabelHash;
    }

    /// <summary>
    /// Immutable baked character profile: stats, perception, beast options, voice masks, and presentation config.
    /// Swappable independently of <see cref="CharacterDataBlob"/> for body-consumption gameplay.
    /// </summary>
    public struct CharacterProfileBlob
    {
        public CharacterStats InitialStats;
        public CharacterVariableStats InitialVariableStats;
        public CharacterPerceptionData CharacterPerception;
        public bool IsBeast;
        public BlobArray<BeastManipulationOptionBlob> BeastManipulationOptions;

        public bool HasDefaultAction;
        public ActionData DefaultAction;
        public uint VoiceEmitMask;
        public uint VoiceListenMask;
        public int VoiceLODOverride;
        public bool ProvideWorkpostHolder;

        public bool EnableAnimation;
        public bool EnableIK;
        public bool EnableProcedural;
        public int InitialAnimation;
        public FixedString64Bytes CompanionPrefabGuid;
    }

    public struct CharacterProfileBlobReference : IComponentData
    {
        public BlobAssetReference<CharacterProfileBlob> Blob;
    }
}
