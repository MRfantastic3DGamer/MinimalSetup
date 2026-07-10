using AI.AIRuntimeDataModels;
using Unity.Collections;
using Unity.Entities;

namespace AI.Voice
{
    public enum VoicePresentationType : byte
    {
        PlayVoice = 0,
        StopVoice = 1,
    }

    public enum VoicePatternMatchMode : byte
    {
        Subsequence = 0,
        StrictConsecutive = 1,
        Window = 2,
    }

    public enum VoiceConditionKind : byte
    {
        SourceIsSelf = 0,
        TargetIsSelf = 1,
        TargetMatchesBoundEntity = 2,
        CategoryMaskIncludes = 3,
        CategoryMaskOverlaps = 4,
        EntityIsQueryResult = 5,
        EventAge = 6,
        ElapsedSinceStep = 7,
    }

    public enum VoiceEntityRole : byte
    {
        Source = 0,
        Target = 1,
        Instigator = 2,
    }

    public enum VoiceTimeReference : byte
    {
        Now = 0,
        PreviousStep = 1,
        FirstStep = 2,
        Step = 3,
    }

    public struct VoiceStepConditionBlob
    {
        public VoiceConditionKind Kind;
        public uint Mask;
        public float ValueA;
        public float ValueB;
        public ushort QueryDefinitionIndex;
        public VoiceEntityRole Role;
        public VoiceTimeReference TimeReference;
        public byte StepIndex;
        public BeliefCondition Comparison;
    }

    public struct VoiceStepBlob
    {
        public EventTypeId EventType;
        public bool BindTargetFromStep;
        public BlobArray<VoiceStepConditionBlob> Conditions;
    }

    public struct VoiceActionBlob
    {
        public VoiceActionId ActionId;
        public ushort Priority;
        public sbyte InstantEvaluationUntilLOD;
        public VoicePresentationType PresentationType;
        public VoicePatternMatchMode MatchMode;
        public float MaxGapSeconds;
        public bool IgnoreUnrelatedEvents;
        public bool SameBoundEntityRequired;
        public bool RequiresQueryRevalidate;
        public ushort RevalidateQueryDefinitionIndex;
        public VoiceEntityRole RevalidateRole;
        public FixedString128Bytes Subtitle;
        public byte Channel;
        public float Duration;
        public uint EmitCategoryMask;
        public byte PlaybackDelayFramesMin;
        public byte PlaybackDelayFramesMax;
        public float Cooldown;
        public uint MaxPlays;
        public bool Exclusive;
        public int MemoryTypeId;
        public BlobArray<VoiceStepBlob> Steps;
    }

    /// <summary>Per-agent cooldown and play-count state for baked voice actions.</summary>
    public struct VoiceActionRuntimeElement : IBufferElementData
    {
        public VoiceActionId ActionId;
        public float LastPlayTime;
        public uint PlayCount;
    }

    /// <summary>Singleton contention registry preventing duplicate exclusive lines.</summary>
    public struct VoiceClaimElement : IBufferElementData
    {
        public VoiceActionId ActionId;
        public Entity BoundTarget;
        public Entity Speaker;
        public uint ClaimEventId;
        public float ClaimedAt;
        public float HardExpireTime;
    }

    public static class VoiceClaimConstants
    {
        public const float HardClaimTtlSeconds = 10f;
    }
}
