using System;
using AI.AIRuntimeDataModels;
using AI.Voice;
using Unity.Mathematics;

namespace Character.CharacterDesign
{
    public static class CharacterDesignSchema
    {
        public const int CurrentVersion = 3;
    }

    [Serializable]
    public class CharacterDesignCompileDocument
    {
        public int SchemaVersion = CharacterDesignSchema.CurrentVersion;
        public string SourceGraphGuid;
        public string CompiledAtUtc;
        public CharacterDesignVariantEntry[] Variants = Array.Empty<CharacterDesignVariantEntry>();

        public bool TryGetVariant(string variantName, out CharacterDesignVariantEntry variant)
        {
            variant = null;
            if (string.IsNullOrWhiteSpace(variantName) || Variants == null)
            {
                return false;
            }

            for (int i = 0; i < Variants.Length; i++)
            {
                if (Variants[i] != null &&
                    string.Equals(Variants[i].VariantName, variantName, StringComparison.Ordinal))
                {
                    variant = Variants[i];
                    return true;
                }
            }

            return false;
        }

        public string[] GetVariantNames()
        {
            if (Variants == null || Variants.Length == 0)
            {
                return Array.Empty<string>();
            }

            var names = new string[Variants.Length];
            for (int i = 0; i < Variants.Length; i++)
            {
                names[i] = Variants[i]?.VariantName ?? string.Empty;
            }

            return names;
        }
    }

    [Serializable]
    public class CharacterDesignVariantEntry
    {
        public string VariantName;
        public CharacterDesignProfileEntry Profile = new();
        public SerializedUtilityAIQuery[] Queries = Array.Empty<SerializedUtilityAIQuery>();
        public SerializedBeliefSelectionRow[] BeliefSelections = Array.Empty<SerializedBeliefSelectionRow>();
        public SerializedActionableEntry[] Actionables = Array.Empty<SerializedActionableEntry>();
        public SerializedBeliefLink[] ProvidedBeliefs = Array.Empty<SerializedBeliefLink>();
        public SerializedBeliefLink[] RequiredBeliefs = Array.Empty<SerializedBeliefLink>();
        public SerializedActuatorMappingEntry[] ActuatorMappings = Array.Empty<SerializedActuatorMappingEntry>();
        public SerializedEventTriggerEntry[] EventTriggers = Array.Empty<SerializedEventTriggerEntry>();
        public SerializedVoiceActionEntry[] VoiceActions = Array.Empty<SerializedVoiceActionEntry>();
    }

    [Serializable]
    public class CharacterDesignProfileEntry
    {
        public CharacterStats InitialStats = CharacterStats.Default;
        public CharacterVariableStatsAuthoring InitialVariableStats;
        public bool IsBeast;
        public SerializedBeastManipulationOption[] BeastManipulationOptions = Array.Empty<SerializedBeastManipulationOption>();
        public CharacterPerceptionData CharacterPerception;
        public int DefaultAction = -1;
        public uint VoiceEmitMask = 1u;
        public uint VoiceListenMask = 1u;
        public int VoiceLODOverride = -1;
        public bool ProvideWorkpostHolder;

        public string CompanionPrefabGuid;
        public int InitialAnimation;
        public bool EnableAnimation = true;
        public bool EnableIK = true;
        public bool EnableProcedural = true;
    }

    [Serializable]
    public struct SerializedBeastManipulationOption
    {
        public string Label;
        public BeastVariableStat Stat;
        public BeastStatModifyMode Mode;
        public float Value;
    }

    [Serializable]
    public struct SerializedUtilityAIQuery
    {
        public UtilityAIQueryType Type;
        public float C0;
        public float C1;
        public float C2;
        public float C3;
        public float C4;
        public float C5;
        public float C6;
        public float C7;
        public float C8;
        public float C9;
        public float C10;
        public float C11;
        public float C12;
        public float C13;
        public float C14;
        public float C15;

        public static SerializedUtilityAIQuery FromQuery(UtilityAIQuery query)
        {
            float4x4 packed = query.Packed;
            return new SerializedUtilityAIQuery
            {
                Type = query.Type,
                C0 = packed.c0.x, C1 = packed.c0.y, C2 = packed.c0.z, C3 = packed.c0.w,
                C4 = packed.c1.x, C5 = packed.c1.y, C6 = packed.c1.z, C7 = packed.c1.w,
                C8 = packed.c2.x, C9 = packed.c2.y, C10 = packed.c2.z, C11 = packed.c2.w,
                C12 = packed.c3.x, C13 = packed.c3.y, C14 = packed.c3.z, C15 = packed.c3.w,
            };
        }

        public UtilityAIQuery ToQuery()
        {
            var packed = new float4x4(
                new float4(C0, C1, C2, C3),
                new float4(C4, C5, C6, C7),
                new float4(C8, C9, C10, C11),
                new float4(C12, C13, C14, C15));
            return new UtilityAIQuery(Type, packed);
        }
    }

    [Serializable]
    public struct SerializedBelief
    {
        public ushort QueryIndex;
        public UtilityAIResultField Field;
        public BeliefCondition Condition;
        public SerializedUtilityAIValue TargetValue;
        public bool UseHysteresis;
        public float HysteresisDelta;

        public static SerializedBelief FromBelief(Belief belief) => new()
        {
            QueryIndex = belief.QueryIndex,
            Field = belief.Field,
            Condition = belief.Condition,
            TargetValue = SerializedUtilityAIValue.FromValue(belief.TargetValue),
            UseHysteresis = belief.UseHysteresis,
            HysteresisDelta = belief.HysteresisDelta,
        };

        public Belief ToBelief() => new(
            QueryIndex,
            Field,
            Condition,
            TargetValue.ToValue(),
            UseHysteresis,
            HysteresisDelta);
    }

    [Serializable]
    public struct SerializedUtilityAIValue
    {
        public float X;
        public float Y;
        public float Z;
        public bool IsVector;
        public bool IsRange;

        public static SerializedUtilityAIValue FromValue(UtilityAIValue value) => new()
        {
            X = value.Float3Value.x,
            Y = value.Float3Value.y,
            Z = value.Float3Value.z,
            IsVector = value.IsVector,
            IsRange = value.IsRange,
        };

        public UtilityAIValue ToValue()
        {
            if (IsVector)
            {
                return new UtilityAIValue(new float3(X, Y, Z));
            }

            if (IsRange)
            {
                return new UtilityAIValue(new float2(X, Y));
            }

            return new UtilityAIValue(X);
        }
    }

    [Serializable]
    public struct SerializedBeliefSelectionRow
    {
        public SerializedBelief Belief;
        public float DefaultValue;
        public ushort QueryIndex;
        public UtilityAIResultField Field;
        public SerializedUtilityAIValue MinValue;
        public SerializedUtilityAIValue MaxValue;
        public SerializedConsiderationFunction Function;
    }

    [Serializable]
    public struct SerializedConsiderationFunction
    {
        public ConsiderationMode Mode;
        public ConsiderationType Type;
        public bool Invert;
        public float M;
        public float K;
        public float Bx;
        public float By;
        public float3 TargetReference;

        public static SerializedConsiderationFunction FromData(ConsiderationFunctionData data) => new()
        {
            Mode = data.Mode,
            Type = data.Type,
            Invert = data.Invert,
            M = data.M,
            K = data.K,
            Bx = data.Bx,
            By = data.By,
            TargetReference = data.TargetReference,
        };

        public ConsiderationFunctionData ToData() =>
            new(Mode, Type, Invert, M, K, By, Bx, TargetReference);
    }

    [Serializable]
    public struct SerializedActionableEntry
    {
        public int ActionId;
        public float ConstCost;
        public UtilityAIResultField CostField;
        public float CostFieldMultiplier;
        public ushort CostQueryIndex;
        public float ConstTime;
        public UtilityAIResultField TimeField;
        public float TimeFieldMultiplier;
        public ushort TimeQueryIndex;
    }

    [Serializable]
    public struct SerializedBeliefLink
    {
        public int ActionableIndex;
        public SerializedBelief Belief;
    }

    [Serializable]
    public struct SerializedActuatorMappingEntry
    {
        public int ActionVariant;
        public ActuatorType ActuatorType;
        public SerializedFloat4x4 PackedConfig;
        public string AvatarMaskGuid;
        public int CompletionMemoryTypeId;
    }

    [Serializable]
    public struct SerializedFloat4x4
    {
        public float C0, C1, C2, C3, C4, C5, C6, C7, C8, C9, C10, C11, C12, C13, C14, C15;

        public static SerializedFloat4x4 FromMatrix(float4x4 matrix)
        {
            return new SerializedFloat4x4
            {
                C0 = matrix.c0.x, C1 = matrix.c0.y, C2 = matrix.c0.z, C3 = matrix.c0.w,
                C4 = matrix.c1.x, C5 = matrix.c1.y, C6 = matrix.c1.z, C7 = matrix.c1.w,
                C8 = matrix.c2.x, C9 = matrix.c2.y, C10 = matrix.c2.z, C11 = matrix.c2.w,
                C12 = matrix.c3.x, C13 = matrix.c3.y, C14 = matrix.c3.z, C15 = matrix.c3.w,
            };
        }

        public float4x4 ToMatrix() => new(
            new float4(C0, C1, C2, C3),
            new float4(C4, C5, C6, C7),
            new float4(C8, C9, C10, C11),
            new float4(C12, C13, C14, C15));
    }

    [Serializable]
    public struct SerializedNavigateConfig
    {
        public float StoppingDistance;
        public bool TrackMovingTarget;
        public float DestinationUpdateInterval;
        public bool CompleteOnArrival;
        public float SpeedMultiplier;
        public bool UseDirectMovementInput;

        public static SerializedNavigateConfig Default => new()
        {
            StoppingDistance = 0.5f,
            TrackMovingTarget = true,
            DestinationUpdateInterval = 0.25f,
            CompleteOnArrival = true,
            SpeedMultiplier = 1f,
        };
    }

    [Serializable]
    public struct SerializedWaitConfig
    {
        public float Duration;
        public bool StopNavigation;
        public int WaitAnimation;

        public static SerializedWaitConfig Default => new()
        {
            Duration = 1f,
            StopNavigation = true,
        };
    }

    [Serializable]
    public struct SerializedEatConfig
    {
        public float ApproachStoppingDistance;
        public float SnapStoppingDistance;
        public float SpeedMultiplier;
        public bool TrackMovingTarget;
        public float DestinationUpdateInterval;
        public bool UseDirectMovementInput;
        public float SatietyIncreasePerSecond;
        public int Animation;

        public static SerializedEatConfig Default => new()
        {
            ApproachStoppingDistance = 1f,
            SnapStoppingDistance = 0.2f,
            SpeedMultiplier = 1f,
            SatietyIncreasePerSecond = 5f,
        };
    }

    [Serializable]
    public struct SerializedEventTriggerEntry
    {
        public ushort TriggerId;
        public ushort QueryDefinitionIndex;
        public SerializedBelief Condition;
        public string OnEnterEvent;
        public string OnExitEvent;
        public EventTriggerEdgeMode EdgeMode;
        public ushort TargetQueryDefinitionIndex;
        public uint CategoryMask;
        public float Cooldown;
        public float HysteresisDelta;
        public bool EmitWhileRagdoll;
        public bool RecordMemory;
        public int MemoryTypeId;
    }

    [Serializable]
    public struct SerializedVoiceActionEntry
    {
        public string ActionId;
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
        public string Subtitle;
        public byte Channel;
        public float Duration;
        public uint EmitCategoryMask;
        public byte PlaybackDelayFramesMin;
        public byte PlaybackDelayFramesMax;
        public float Cooldown;
        public uint MaxPlays;
        public bool Exclusive;
        public int MemoryTypeId;
        public string ClipGuid;
        public SerializedVoiceStepEntry[] Steps;
    }

    [Serializable]
    public struct SerializedVoiceStepEntry
    {
        public string EventType;
        public bool BindTargetFromStep;
        public SerializedVoiceConditionEntry[] Conditions;
    }

    [Serializable]
    public struct SerializedVoiceConditionEntry
    {
        public VoiceConditionKind Kind;
        public VoiceEntityRole Role;
        public ushort QueryDefinitionIndex;
        public uint Mask;
        public BeliefCondition Comparison;
        public byte StepIndex;
        public float ValueMs;
        public float MinMs;
        public float MaxMs;
        public VoiceTimeReference TimeReference;
    }
}
