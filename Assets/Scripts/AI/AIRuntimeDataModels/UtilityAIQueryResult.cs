using System;
using System.Runtime.InteropServices;
using AI.Schedule;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace AI.AIRuntimeDataModels
{
    #region Result Data Structs

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct EntityHeader
    {
        public float3 Position;
        public float Distance;
        public int ID;
    }

    // Stats

    [StructLayout(LayoutKind.Sequential)]
    public readonly struct SurvivalStats
    {
        public readonly float Satiety;
        public readonly float Hydration;
        public readonly float Energy;
        public readonly float Vitality;

        public bool IsCritical => Satiety <= 0.1f || Hydration <= 0.1f || Vitality <= 0.2f;

        public SurvivalStats(float satiety, float hydration, float energy, float vitality)
        {
            Satiety = satiety;
            Hydration = hydration;
            Energy = energy;
            Vitality = vitality;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly struct EnvironmentalStats
    {
        public readonly float Temperature;
        public readonly float Cleanliness;
        public readonly float Oxygen;
        public readonly float Toxicity;

        public EnvironmentalStats(float temperature, float cleanliness, float oxygen, float toxicity)
        {
            Temperature = temperature;
            Cleanliness = cleanliness;
            Oxygen = oxygen;
            Toxicity = toxicity;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly struct PsychologicalStats
    {
        public readonly float Curiosity;
        public readonly float Stress;
        public readonly float Aggression;
        public readonly float SocialBattery;
        public readonly float Comfort;
        public readonly float Craving;

        public PsychologicalStats(float curiosity, float stress, float aggression, float socialBattery, float comfort,
            float craving)
        {
            Curiosity = curiosity;
            Stress = stress;
            Aggression = aggression;
            SocialBattery = socialBattery;
            Comfort = comfort;
            Craving = craving;
        }
    }

    // Inventory & Equipment
    [Flags]
    public enum ItemContainerResultFlags : byte
    {
        None = 0,
        HasMatch = 1 << 0,
        IsValid = 1 << 1,
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ItemContainerResultData
    {
        public int Value;
        public uint MatchedItemTypeId;
        public byte MatchedBoneTypeId;
        public byte Flags;
        private byte _pad0;
        private ushort _pad1;

        public bool HasMatch => (Flags & (byte)ItemContainerResultFlags.HasMatch) != 0;
        public bool IsValid => (Flags & (byte)ItemContainerResultFlags.IsValid) != 0;
    }

    [Obsolete("Use ItemContainerResultData.")]
    public struct InventoryCountData
    {
        public int Count;
    }

    [Obsolete("Use ItemContainerResultData.")]
    public struct EquipmentStateData
    {
        public int Mask;

        public bool IsEquipped => (Mask & (1 << 0)) != 0;
        public bool InLHand => (Mask & (1 << 1)) != 0;
        public bool InRHand => (Mask & (1 << 2)) != 0;
        public bool InChest => (Mask & (1 << 3)) != 0;
        public bool InHead => (Mask & (1 << 4)) != 0;
    }

    // Items
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ClosestItemData
    {
        public EntityHeader Header;
        public int ItemMask;
        public Entity Entity;

        public float3 Position => Header.Position;
        public float Distance => Header.Distance;
        public int ID => Header.ID;
        public int ItemTypeMask => ItemMask;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct AverageItemData
    {
        public float3 AveragePosition;
        public float AverageDistance;
        public int ItemMask;
        public float IsAverage;
        public int ItemsCount;

        public int ItemTypeMask => ItemMask;
        public bool IsAverageValue => IsAverage > 0f;
    }

    // Agents
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ClosestAgentData
    {
        public Entity Entity;
        public float3 Position;
        public float Distance;
        public CharacterFactionTag FactionMask;
        public float ForwardAngle;

        public float3 ForwardNormal
        {
            get
            {
                math.sincos(ForwardAngle, out float s, out float c);
                return new float3(s, 0, c);
            }
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct AverageAgentData
    {
        public float3 AveragePosition;
        public float AverageDistance;
        /// <summary>
        /// Mean or max of neighbours' baked <see cref="GameData.Characters.CharacterPerceptionData.PerceivedPower"/>, per query setting.
        /// </summary>
        public float PerceivedPower;
        public int AgentsCount;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct InteractionSlotData
    {
        public EntityHeader Header;
        public float ForwardAngle;
        public int SlotIndex;
        public InteractionType Type;
        public InteractionState SlotAllocationState;
        public InteractorInteractionState InteractionState;
        public Entity InteractableEntity;

        public float3 Position => Header.Position;
        public float Distance => Header.Distance;
        public int ID => Header.ID;
        public float3 ForwardNormal => new float3(math.sin(ForwardAngle), 0f, math.cos(ForwardAngle));
    }

    // Position
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct PositionResultData
    {
        public float3 Position;
        public float ForwardAngle;
        public float3 Speed;

        public float3 ForwardNormal => new float3(math.sin(ForwardAngle), 0, math.cos(ForwardAngle));
        public float3 UpNormal => new float3(0f, 1f, 0f);
    }

    #region Threat
    // Threats
    public enum ThreatType : int
    {
        RadialSweep = 0,
        AOE = 1,
        Thrust = 2,
        Cone = 3,
        Ring = 4,
        Capsule = 5,
        SweepingBeam = 6,
        TrackingOrb = 7
    }

// ---------------------------------------------------------
// 1. INDIVIDUAL THREAT STRUCTS (Max 60 bytes each)
// ---------------------------------------------------------

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct RadialSweepThreatData
    {
        public float3 Center; // 12 bytes
        public float Radius; // 4 bytes
        public float3 Rotation; // 12 bytes
        public float Speed; // 4 bytes

        public float Threat; // 4 bytes
        // Total: 36 bytes
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct AOEThreatData
    {
        public float3 Center; // 12 bytes
        public float ExplosionRadius; // 4 bytes
        public float3 Speed; // 12 bytes
        public float ExplosionTime; // 4 bytes

        public float Threat; // 4 bytes
        // Total: 36 bytes
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ThrustThreatData
    {
        public float3 Center; // 12 bytes
        public float3 Speed; // 12 bytes
        public float ExplosionTime; // 4 bytes
        public float3 WeaponSize; // 12 bytes

        public float Threat; // 4 bytes
        // Total: 44 bytes
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ConeThreatData
    {
        public float3 Center; // 12 bytes
        public quaternion Rotation; // 16 bytes (Forward direction)
        public float Radius; // 4 bytes (Length of cone)
        public float AngleRadians; // 4 bytes (Width of cone arc)
        public float ImpactTime; // 4 bytes

        public float Threat; // 4 bytes
        // Total: 44 bytes
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct RingThreatData
    {
        public float3 Center; // 12 bytes
        public float InnerRadius; // 4 bytes (Safe zone)
        public float OuterRadius; // 4 bytes (Danger zone)
        public float ExpansionRate; // 4 bytes (Speed of ring growth)

        public float Threat; // 4 bytes
        // Total: 28 bytes
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct CapsuleThreatData
    {
        public float3 StartPoint; // 12 bytes (Base of the capsule)
        public float3 EndPoint; // 12 bytes (Tip of the capsule)
        public float Radius; // 4 bytes (Thickness)
        public float Speed; // 4 bytes

        public float Threat; // 4 bytes
        // Total: 36 bytes
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SweepingBeamThreatData
    {
        public float3 Pivot; // 12 bytes
        public float Length; // 4 bytes
        public float Width; // 4 bytes
        public quaternion StartRot; // 16 bytes (Starting angle)
        public float AngularVelocity; // 4 bytes (Rotation speed)

        public float Threat; // 4 bytes
        // Total: 44 bytes
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct TrackingOrbThreatData
    {
        public float3 CurrentPosition; // 12 bytes
        public float3 CurrentVelocity; // 12 bytes
        public float Radius; // 4 bytes
        public float TurnRate; // 4 bytes (Homing strength)

        public float Threat; // 4 bytes
        // Total: 36 bytes
    }

// ---------------------------------------------------------
// 2. THE MASTER UNION STRUCT (Exactly 64 bytes)
// ---------------------------------------------------------

    [StructLayout(LayoutKind.Explicit, Size = 64)]
    public struct ThreatData
    {
        // Offset 0: The Discriminator (4 bytes)
        [FieldOffset(0)] public ThreatType Type;

        // Offset 4: The Union Data (Overlapping memory space starting after the enum)
        // The largest struct here is 44 bytes. 
        // 4 (enum) + 44 (data) = 48 bytes utilized. 
        // The 'Size = 64' layout pads the remaining 16 bytes perfectly.

        [FieldOffset(4)] public RadialSweepThreatData Radial;

        [FieldOffset(4)] public AOEThreatData AOE;

        [FieldOffset(4)] public ThrustThreatData Thrust;

        [FieldOffset(4)] public ConeThreatData Cone;

        [FieldOffset(4)] public RingThreatData Ring;

        [FieldOffset(4)] public CapsuleThreatData Capsule;

        [FieldOffset(4)] public SweepingBeamThreatData SweepingBeam;

        [FieldOffset(4)] public TrackingOrbThreatData TrackingOrb;
    }
    #endregion

    #region Notification
    public enum NotificationType
    {
        None = 0,
        HelpRequest = 1,
        PropagateKnowledge = 2,
    }
    
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct HelpRequestData
    {
        public Entity ThreateningEntity;
        public float3 ThreateningPosition;
        public float ThreateningDistance;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct PropagateKnowledgeData
    {
        public ushort AgentsQueryDefinitionIndex;
        public ushort Padding;
        public int MemoryTypeId;
    }

    
    [StructLayout(LayoutKind.Explicit, Size = 64)]
    public struct NotificationResultData
    {
        [FieldOffset(0)] public NotificationType type;
        [FieldOffset(4)] public int SourceFactionId;
        [FieldOffset(8)] public float Urgency;
        [FieldOffset(12)] public float3 Position;
        [FieldOffset(24)] public HelpRequestData HelpRequestData;
        [FieldOffset(24)] public PropagateKnowledgeData PropagateKnowledgeData;
    }
    #endregion

    #endregion

    /// <summary>Result of evaluating <see cref="PersonalMemoryMatchQueryData"/> against an agent memory queue.</summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct PersonalMemoryMatchResultData
    {
        public byte Matches;

        public bool MatchesValue => Matches != 0;
    }

    /// <summary>Result of resolving a path hash against the baked <see cref="AI.Schedule.ScheduleBlob"/>.</summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ScheduleResultData
    {
        public uint PathNameHash;
        public int PathIndex;
        public int StepCount;
        public byte IsValid;

        public bool HasPath => IsValid != 0;
    }

    /// <summary>Result of resolving a single step on a baked schedule path.</summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ScheduleStepResultData
    {
        public float3 Position;
        public float Rotation;
        public Entity ParentEntity;
        public byte IsValid;
        public int StepIndex;
        public uint PathNameHash;
        public float Distance;

        public bool HasStep => IsValid != 0;

        public static ScheduleStepResultData None => new()
        {
            IsValid = 0,
            StepIndex = -1,
            PathNameHash = 0,
            Distance = float.MaxValue,
        };
    }

    /// <summary>
    /// Pooled actuator execution state for <see cref="StatsType.ActuatorState"/> self-stats queries.
    /// Header (20 B) + <see cref="VariablesSnapshot"/> (44 B) = 64 B pack limit.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4, Size = 64)]
    public unsafe struct ActuatorStateResultData
    {
        public const int VariablesSnapshotBytes = 44;

        public byte IsValid;
        public byte ActuatorType;
        public byte HasActiveAction;
        public byte IsComplete;
        public byte PreventInterruption;
        public byte Padding0;
        public byte Padding1;
        public byte Padding2;
        public float TimeInAction;
        public int ActuatorInstanceId;
        public int ActionVariant;
        public fixed byte VariablesSnapshot[VariablesSnapshotBytes];

        public bool IsValidResult => IsValid != 0;
        public bool HasActiveActionValue => HasActiveAction != 0;
        public bool IsCompleteValue => IsComplete != 0;
        public bool PreventInterruptionValue => PreventInterruption != 0;
        public ActuatorType ActuatorTypeValue => (ActuatorType)ActuatorType;

        public static ActuatorStateResultData Invalid => new()
        {
            IsValid = 0,
            ActuatorType = 0,
            HasActiveAction = 0,
            IsComplete = 0,
            PreventInterruption = 0,
            TimeInAction = 0f,
            ActuatorInstanceId = 0,
            ActionVariant = -1,
        };
    }

    /// <summary>
    /// Pooled modular movement state for <see cref="StatsType.MovementState"/> self-stats queries.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct MovementStateResultData
    {
        public byte IsValid;
        public byte CurrentState;
        public byte PreviousState;
        public byte IsSprinting;
        public byte IsRunning;
        public byte Padding0;
        public byte Padding1;
        public byte Padding2;
        public float TimeInState;
        public float JumpBufferTimer;
        public float MovementInputMagnitude;
        public float StateTime;
        public float StateScalar;
        public float VerticalVelocity;
        public int StatePhase;

        public bool IsValidResult => IsValid != 0;
        public bool IsSprintingValue => IsSprinting != 0;
        public bool IsRunningValue => IsRunning != 0;
        public CharacterState CurrentStateValue => (CharacterState)CurrentState;
        public CharacterState PreviousStateValue => (CharacterState)PreviousState;

        public static MovementStateResultData Invalid => new()
        {
            IsValid = 0,
            CurrentState = (byte)CharacterState.None,
            PreviousState = (byte)CharacterState.None,
            IsSprinting = 0,
            IsRunning = 0,
            TimeInState = 0f,
            JumpBufferTimer = 0f,
            MovementInputMagnitude = 0f,
            StateTime = 0f,
            StateScalar = 0f,
            VerticalVelocity = 0f,
            StatePhase = 0,
        };
    }

    /// <summary>
    /// Persisted state for a <see cref="SensedAgentMemoryQueryData"/>. Lives in the query buffer across ticks so
    /// the sensor system can integrate perception over time and retain the last known position of a remembered agent.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SensedAgentMemoryResultData
    {
        public Entity RememberedAgent;
        public float3 LastViewedPosition;
        /// <summary>Awareness of the remembered agent in the [0,1] range.</summary>
        public float Perception;
        /// <summary>Distance to the agent the last tick it was visible.</summary>
        public float LastSeenDistance;
        /// <summary>Nonzero when the referenced sensed-agent query found the agent this tick.</summary>
        public int IsVisible;

        public bool IsVisibleNow => IsVisible != 0;
        public bool HasMemory => RememberedAgent != Entity.Null;
    }

    [Serializable]
    public readonly struct UtilityAIQueryResult : IEquatable<UtilityAIQueryResult>
    {

        public readonly UtilityAIResultType ResultType;
        public readonly float4x4 Packed;

        public UtilityAIQueryResult(UtilityAIResultType type, float4x4 packed)
        {
            ResultType = type;
            Packed = packed;
        }

        public override bool Equals(object obj) => obj is UtilityAIQueryResult other && Equals(other);

        public bool TryGetPosition(out float3 position)
        {
            switch (ResultType)
            {
                case UtilityAIResultType.ClosestItem:
                    position = this.AsUnsafe<ClosestItemData>().Position;
                    return true;
                case UtilityAIResultType.ClosestAgent:
                    position = this.AsUnsafe<ClosestAgentData>().Position;
                    return true;
                case UtilityAIResultType.Position:
                    position = this.AsUnsafe<PositionResultData>().Position;
                    return true;
                case UtilityAIResultType.AverageAgent:
                    position = this.AsUnsafe<AverageAgentData>().AveragePosition;
                    return true;
                case UtilityAIResultType.AverageItem:
                    position = this.AsUnsafe<AverageItemData>().AveragePosition;
                    return true;
                case UtilityAIResultType.InteractionSlot:
                    position = this.AsUnsafe<InteractionSlotData>().Position;
                    return true;
                case UtilityAIResultType.MechanismInteractionSlot:
                    position = this.AsUnsafe<MechanismInteractionSlotResultData>().Position;
                    return true;
                case UtilityAIResultType.Notification:
                {
                    var data = this.AsUnsafe<NotificationResultData>();
                    position = data.Position;
                    return true;
                }
                case UtilityAIResultType.RadialSweepThreat:
                    position = this.AsUnsafe<RadialSweepThreatData>().Center;
                    return true;
                case UtilityAIResultType.AOEThreat:
                    position = this.AsUnsafe<AOEThreatData>().Center;
                    return true;
                case UtilityAIResultType.ThrustThreat:
                    position = this.AsUnsafe<ThrustThreatData>().Center;
                    return true;
                case UtilityAIResultType.SensedAgentMemory:
                    position = this.AsUnsafe<SensedAgentMemoryResultData>().LastViewedPosition;
                    return true;
                case UtilityAIResultType.Workpost:
                {
                    var data = this.AsUnsafe<WorkpostResultData>();
                    if (!data.HasWorkpost)
                    {
                        position = default;
                        return false;
                    }
                    position = data.Position;
                    return true;
                }
                case UtilityAIResultType.ScheduleStep:
                {
                    var data = this.AsUnsafe<ScheduleStepResultData>();
                    if (!data.HasStep)
                    {
                        position = default;
                        return false;
                    }
                    position = data.Position;
                    return true;
                }
                default:
                    position = default;
                    return false;
            }
        }

        public bool TryGetRotation(out float yawRadians)
        {
            switch (ResultType)
            {
                case UtilityAIResultType.ScheduleStep:
                {
                    var data = this.AsUnsafe<ScheduleStepResultData>();
                    if (!data.HasStep)
                    {
                        yawRadians = default;
                        return false;
                    }
                    yawRadians = data.Rotation;
                    return true;
                }
                case UtilityAIResultType.InteractionSlot:
                    yawRadians = this.AsUnsafe<InteractionSlotData>().ForwardAngle;
                    return true;
                case UtilityAIResultType.MechanismInteractionSlot:
                    yawRadians = this.AsUnsafe<MechanismInteractionSlotResultData>().ForwardAngle;
                    return true;
                case UtilityAIResultType.Position:
                    yawRadians = this.AsUnsafe<PositionResultData>().ForwardAngle;
                    return true;
                case UtilityAIResultType.RadialSweepThreat:
                {
                    var rot = this.AsUnsafe<RadialSweepThreatData>().Rotation;
                    yawRadians = rot.y;
                    return true;
                }
                default:
                    yawRadians = default;
                    return false;
            }
        }

        public bool TryGetHelpRequestThreateningPosition(out float3 position)
        {
            if (ResultType != UtilityAIResultType.Notification)
            {
                position = default;
                return false;
            }

            position = this.AsUnsafe<NotificationResultData>().HelpRequestData.ThreateningPosition;
            return true;
        }

        public bool TryGetDistance(out float distance)
        {
            switch (ResultType)
            {
                case UtilityAIResultType.ClosestItem:
                    distance = this.AsUnsafe<ClosestItemData>().Distance;
                    return true;
                case UtilityAIResultType.AverageItem:
                    distance = this.AsUnsafe<AverageItemData>().AverageDistance;
                    return true;
                case UtilityAIResultType.ClosestAgent:
                    distance = this.AsUnsafe<ClosestAgentData>().Distance;
                    return true;
                case UtilityAIResultType.AverageAgent:
                    distance = this.AsUnsafe<AverageAgentData>().AverageDistance;
                    return true;
                case UtilityAIResultType.InteractionSlot:
                    distance = this.AsUnsafe<InteractionSlotData>().Distance;
                    return true;
                case UtilityAIResultType.MechanismInteractionSlot:
                    distance = this.AsUnsafe<MechanismInteractionSlotResultData>().Distance;
                    return true;
                case UtilityAIResultType.Workpost:
                {
                    var data = this.AsUnsafe<WorkpostResultData>();
                    if (!data.HasWorkpost)
                    {
                        distance = default;
                        return false;
                    }
                    distance = data.Distance;
                    return true;
                }
                case UtilityAIResultType.Notification:
                    distance = this.AsUnsafe<NotificationResultData>().HelpRequestData.ThreateningDistance;
                    return true;
                case UtilityAIResultType.SensedAgentMemory:
                {
                    var data = this.AsUnsafe<SensedAgentMemoryResultData>();
                    if (!data.HasMemory)
                    {
                        distance = default;
                        return false;
                    }
                    distance = data.LastSeenDistance;
                    return true;
                }
                case UtilityAIResultType.ScheduleStep:
                {
                    var data = this.AsUnsafe<ScheduleStepResultData>();
                    if (!data.HasStep)
                    {
                        distance = default;
                        return false;
                    }
                    distance = data.Distance;
                    return true;
                }
                default:
                    distance = default;
                    return false;
            }
        }

        public bool TryGetMatchCount(out int count)
        {
            switch (ResultType)
            {
                case UtilityAIResultType.AverageItem:
                    count = this.AsUnsafe<AverageItemData>().ItemsCount;
                    return true;
                case UtilityAIResultType.AverageAgent:
                    count = this.AsUnsafe<AverageAgentData>().AgentsCount;
                    return true;
                default:
                    count = default;
                    return false;
            }
        }

        public bool TryGetThreatValue(out float threat)
        {
            switch (ResultType)
            {
                case UtilityAIResultType.RadialSweepThreat:
                    threat = this.AsUnsafe<RadialSweepThreatData>().Threat;
                    return true;
                case UtilityAIResultType.AOEThreat:
                    threat = this.AsUnsafe<AOEThreatData>().Threat;
                    return true;
                case UtilityAIResultType.ThrustThreat:
                    threat = this.AsUnsafe<ThrustThreatData>().Threat;
                    return true;
                default:
                    threat = default;
                    return false;
            }
        }

        public bool TryGetEntity(out Entity entity) =>
            EntityQueryResultUtility.TryGetEntity(in this, out entity);

        public bool TryGetEntityId(out ulong entityId) =>
            EntityQueryResultUtility.TryGetEntityId(in this, out entityId);


        public bool Equals(UtilityAIQueryResult other)
            => ResultType == other.ResultType && Packed.Equals(other.Packed);

        public override int GetHashCode() => HashCode.Combine((int)ResultType, Packed);

        public static bool operator ==(UtilityAIQueryResult left, UtilityAIQueryResult right) => left.Equals(right);
        public static bool operator !=(UtilityAIQueryResult left, UtilityAIQueryResult right) => !left.Equals(right);

        public static readonly UtilityAIQueryResult NoItemContainerMatch =
            UtilityAIResultFactory.ItemContainer(default);

        public static readonly UtilityAIQueryResult NoServivalStats =
            UtilityAIResultFactory.SurvivalStats(100f, 100f, 100f, 100f);

        public static readonly UtilityAIQueryResult NoClosestAgent = UtilityAIResultFactory.ClosestAgent(
            float3.zero,
            float.MaxValue,
            0f,
            CharacterFactionTag.None,
            default);

        public static readonly UtilityAIQueryResult NoClosestItem = UtilityAIResultFactory.ClosestItem(
            float3.zero,
            float.MaxValue,
            0,
            0);

        public static readonly UtilityAIQueryResult NoInteractionSlot = UtilityAIResultFactory.InteractionSlot(
            float3.zero,
            float.MaxValue,
            0f,
            -1,
            -1,
            InteractionType.None,
            InteractionState.Free,
            InteractorInteractionState.NotInteracting,
            Entity.Null);

        public static readonly UtilityAIQueryResult NoClosestHelpRequiredNotification =
            UtilityAIResultFactory.Notification(
                helpRequestData: new HelpRequestData
                {
                    ThreateningEntity = default,
                    ThreateningPosition = default,
                },
                urgency: -1,
                position: float3.zero);

        public static readonly UtilityAIQueryResult NoWorkpost =
            UtilityAIResultFactory.Workpost(WorkpostResultData.None);

        public static readonly UtilityAIQueryResult NoSchedule =
            UtilityAIResultFactory.Schedule(new ScheduleResultData
            {
                PathNameHash = 0,
                PathIndex = -1,
                StepCount = 0,
                IsValid = 0,
            });

        public static readonly UtilityAIQueryResult NoScheduleStep =
            UtilityAIResultFactory.ScheduleStep(ScheduleStepResultData.None);

        public static readonly UtilityAIQueryResult NoPersonalMemoryMatch =
            UtilityAIResultFactory.PersonalMemoryMatch(false);

        public static readonly UtilityAIQueryResult NoMechanism =
            UtilityAIResultFactory.Mechanism(new MechanismResultData
            {
                IsValid = false,
                MechanismRootEntity = Entity.Null,
            });

        public static readonly UtilityAIQueryResult NoMechanismInteractionSlot =
            UtilityAIResultFactory.MechanismInteractionSlot(default);

        public static readonly UtilityAIQueryResult NoSensedAgentMemory =
            UtilityAIResultFactory.SensedAgentMemory(
                Entity.Null,
                float3.zero,
                0f,
                float.MaxValue,
                false);

        public static readonly UtilityAIQueryResult NoPsychologicalStats =
            UtilityAIResultFactory.PsychologicalStats(new CharacterVariableStats
            {
                Aggression = 0,
                Comfort = 0,
                Craving = 0,
                Curiosity = 0,
                Drowsiness = 0,
                SocialBattery = 0,
                Stress = 0
            });

        public static readonly UtilityAIQueryResult NoActuatorState =
            UtilityAIResultFactory.ActuatorState(ActuatorStateResultData.Invalid);

        public static readonly UtilityAIQueryResult NoMovementState =
            UtilityAIResultFactory.MovementState(MovementStateResultData.Invalid);
    }

    public static class UtilityAIResultFactory
    {
        #region stats

        public static UtilityAIQueryResult SurvivalStats(CharacterStats  stats)
        {
            return SurvivalStats(stats.Satiety, stats.Hydration, stats.Energy, stats.Vitality);
        }

        public static UtilityAIQueryResult SurvivalStats(float satiety, float hydration, float energy, float vitality)
        {
            var data = new SurvivalStats(satiety, hydration, energy, vitality);
            return new UtilityAIQueryResult(UtilityAIResultType.SurvivalStats, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult EnvironmentalStats(float temperature, float cleanliness, float oxygen,
            float toxicity)
        {
            var data = new EnvironmentalStats(temperature, cleanliness, oxygen, toxicity);
            return new UtilityAIQueryResult(UtilityAIResultType.EnvironmentalStats, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult PsychologicalStats(CharacterVariableStats stats)
        {
            return PsychologicalStats(
                stats.Curiosity,
                stats.Stress,
                stats.Aggression,
                stats.SocialBattery,
                stats.Comfort,
                stats.Craving);
        }

        public static UtilityAIQueryResult PsychologicalStats(float curiosity, float stress, float aggression,
            float socialBattery, float comfort, float craving)
        {
            var data = new PsychologicalStats(curiosity, stress, aggression, socialBattery, comfort, craving);
            return new UtilityAIQueryResult(UtilityAIResultType.PsychologicalStats, DataLayoutUtils.Pack(data));
        }

        #endregion

        #region Inventory / Equipment

        public static UtilityAIQueryResult ItemContainer(in ItemContainerResultData data)
        {
            return new UtilityAIQueryResult(UtilityAIResultType.ItemContainerResult, DataLayoutUtils.Pack(data));
        }

        [Obsolete("Use ItemContainer.")]
        public static UtilityAIQueryResult InventoryCount(int count)
        {
            return ItemContainer(new ItemContainerResultData
            {
                Value = count,
                Flags = (byte)(ItemContainerResultFlags.HasMatch | ItemContainerResultFlags.IsValid),
            });
        }

        [Obsolete("Use ItemContainer.")]
        public static UtilityAIQueryResult EquipmentState(bool equipped, bool lHand, bool rHand, bool chest, bool head)
        {
            bool any = equipped || lHand || rHand || chest || head;
            return ItemContainer(new ItemContainerResultData
            {
                Value = any ? 1 : 0,
                Flags = (byte)((any ? ItemContainerResultFlags.HasMatch : 0) | ItemContainerResultFlags.IsValid),
            });
        }

        #endregion

        #region Item

        public static UtilityAIQueryResult ClosestItem(float3 pos, float dist, int typeMask, int id, Entity entity = default)
        {
            var data = new ClosestItemData
            {
                Header = new EntityHeader
                {
                    Position = pos,
                    Distance = dist,
                    ID = id
                },
                ItemMask = typeMask,
                Entity = entity,
            };
            return new UtilityAIQueryResult(UtilityAIResultType.ClosestItem, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult AverageItem(float3 avgPos, float avgDist, int mask, int count)
        {
            var data = new AverageItemData
            {
                AveragePosition = avgPos,
                AverageDistance = avgDist,
                ItemMask = mask,
                IsAverage = 1.0f,
                ItemsCount = count
            };
            return new UtilityAIQueryResult(UtilityAIResultType.AverageItem, DataLayoutUtils.Pack(data));
        }

        #endregion

        #region Agent

        public static UtilityAIQueryResult ClosestAgent(float3 pos, float dist, float angle,
            CharacterFactionTag factionMask, Entity entity)
        {
            var data = new ClosestAgentData
            {
                Entity = entity,
                Position = pos,
                Distance = dist,
                FactionMask = factionMask,
                ForwardAngle = angle
            };
            return new UtilityAIQueryResult(UtilityAIResultType.ClosestAgent, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult AverageAgent(float3 avgPos, float avgDist, CharacterFactionTag factionsMask,
            int agentsCount, float perceivedPower)
        {
            var data = new AverageAgentData
            {
                AveragePosition = avgPos,
                AverageDistance = avgDist,
                PerceivedPower = perceivedPower,
                AgentsCount = agentsCount
            };
            return new UtilityAIQueryResult(UtilityAIResultType.AverageAgent, DataLayoutUtils.Pack(data));
        }

        #endregion

        public static UtilityAIQueryResult InteractionSlot(
            float3 pos,
            float dist,
            float forwardAngle,
            int interactableId,
            int slotIndex,
            InteractionType type,
            InteractionState slotState,
            InteractorInteractionState interactorState,
            Entity interactableEntity = default)
        {
            var data = new InteractionSlotData
            {
                Header = new EntityHeader
                {
                    Position = pos,
                    Distance = dist,
                    ID = interactableId
                },
                ForwardAngle = forwardAngle,
                SlotIndex = slotIndex,
                Type = type,
                SlotAllocationState = slotState,
                InteractionState = interactorState,
                InteractableEntity = interactableEntity
            };
            return new UtilityAIQueryResult(UtilityAIResultType.InteractionSlot, DataLayoutUtils.Pack(data));
        }

        #region Position

        public static UtilityAIQueryResult Position(PositionData positionData)
        {
            var data = new PositionResultData
            {
                Position = positionData.Position,
                ForwardAngle = positionData.ForwardAngle,
                Speed = positionData.Speed
            };
            return new UtilityAIQueryResult(UtilityAIResultType.Position, DataLayoutUtils.Pack(data));
        }

        #endregion

        #region Threat
        // TODO:
        #endregion

        #region Notification

        public static UtilityAIQueryResult Notification(HelpRequestData helpRequestData, float urgency, float3 position)
        {
            var data = new NotificationResultData
            {
                type = NotificationType.HelpRequest,
                HelpRequestData = helpRequestData,
                Urgency = urgency,
                Position = position,
            };
            return new UtilityAIQueryResult(UtilityAIResultType.Notification, DataLayoutUtils.Pack(data));
        }

        #endregion

        #region Workpost

        public static UtilityAIQueryResult Workpost(WorkpostResultData data)
        {
            return new UtilityAIQueryResult(UtilityAIResultType.Workpost, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult Schedule(ScheduleResultData data)
        {
            return new UtilityAIQueryResult(UtilityAIResultType.Schedule, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult ScheduleStep(ScheduleStepResultData data)
        {
            return new UtilityAIQueryResult(UtilityAIResultType.ScheduleStep, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult Mechanism(MechanismResultData data)
        {
            return new UtilityAIQueryResult(UtilityAIResultType.Mechanism, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult MechanismInteractionSlot(MechanismInteractionSlotResultData data)
        {
            return new UtilityAIQueryResult(UtilityAIResultType.MechanismInteractionSlot, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult PersonalMemoryMatch(bool matches)
        {
            var data = new PersonalMemoryMatchResultData
            {
                Matches = (byte)(matches ? 1 : 0),
            };
            return new UtilityAIQueryResult(UtilityAIResultType.PersonalMemoryMatch, DataLayoutUtils.Pack(data));
        }

        #endregion

        #region Sensed agent memory

        public static UtilityAIQueryResult SensedAgentMemory(
            Entity rememberedAgent,
            float3 lastViewedPosition,
            float perception,
            float lastSeenDistance,
            bool isVisible)
        {
            var data = new SensedAgentMemoryResultData
            {
                RememberedAgent = rememberedAgent,
                LastViewedPosition = lastViewedPosition,
                Perception = perception,
                LastSeenDistance = lastSeenDistance,
                IsVisible = isVisible ? 1 : 0,
            };
            return new UtilityAIQueryResult(UtilityAIResultType.SensedAgentMemory, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult SensedAgentMemory(SensedAgentMemoryResultData data)
        {
            return new UtilityAIQueryResult(UtilityAIResultType.SensedAgentMemory, DataLayoutUtils.Pack(data));
        }

        #endregion

        #region Actuator state

        public static UtilityAIQueryResult ActuatorState(ActuatorStateResultData data)
        {
            return new UtilityAIQueryResult(UtilityAIResultType.ActuatorState, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQueryResult MovementState(MovementStateResultData data)
        {
            return new UtilityAIQueryResult(UtilityAIResultType.MovementState, DataLayoutUtils.Pack(data));
        }

        #endregion
    }

    public static class UtilityAIResultExtensions
    {
        public static T As<T>(this UtilityAIQueryResult r, UtilityAIResultType expectedType) where T : unmanaged
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (r.ResultType != expectedType)
                throw new InvalidOperationException($"Type Mismatch! Expected {expectedType}, got {r.ResultType}");
#endif
            return DataLayoutUtils.Unpack<T>(r.Packed);
        }

        public static T AsUnsafe<T>(this UtilityAIQueryResult r) where T : unmanaged
        {
            return DataLayoutUtils.Unpack<T>(r.Packed);
        }
    }
}