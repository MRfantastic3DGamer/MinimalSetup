using System;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    public enum SensorQueryMode : byte
    {
        Closest = 0,
        Average = 1,
        InteractionSlot = 2,
        Notification = 3,
    }

    /// <summary>
    /// How to combine <see cref="GameData.Characters.CharacterPerceptionData.PerceivedPower"/> from selected agents in average sensed-agent queries.
    /// </summary>
    public enum PerceivedPowerAggregationMode : byte
    {
        Average = 0,
        Max = 1,
    }

    #region Query Data Structs
    
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ItemContainerQueryData
    {
        /// <summary>0 = wildcard (match any type).</summary>
        public uint ItemTypeId;

        /// <summary>0 = ignore categories. Else require (itemType.CategoryMask &amp; CategoryMask) != 0.</summary>
        public uint CategoryMask;

        private int _modeAndBone;

        /// <summary>Equipment only: 0 = any bone. Inventory queries ignore this.</summary>
        public byte BoneTypeId
        {
            get => (byte)((_modeAndBone >> 8) & 0xFF);
            set => _modeAndBone = (_modeAndBone & ~(0xFF << 8)) | ((value & 0xFF) << 8);
        }

        [Obsolete("Query mode removed; beliefs read result fields directly.")]
        public ItemContainerQueryMode Mode
        {
            get => ItemContainerQueryMode.Count;
            set { }
        }

        [Obsolete("Use ItemTypeId.")]
        public int ItemType
        {
            get => (int)ItemTypeId;
            set => ItemTypeId = (uint)value;
        }
    }

    [Obsolete("Item container queries always populate all result fields; filter via ItemTypeId, CategoryMask, BoneTypeId.")]
    public enum ItemContainerQueryMode : byte
    {
        Count = 0,
        HasAny = 1,
        MatchBone = 2,
        ResolveBone = 3,
    }

    [Obsolete("Use ItemContainerQueryData.")]
    public struct InventoryQueryData
    {
        public int ItemTypeId;

        public int ItemType => ItemTypeId;
    }

    [Obsolete("Use ItemContainerQueryData.")]
    public struct EquipmentQueryData
    {
        public int ItemTypeId;

        public int ItemType => ItemTypeId;
    }
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SensedItemQueryData
    {
        public int ItemTypeMask;
        public bool InLineOfSight;
        public SensorQueryMode Mode;
        public InteractionType InteractionType;
        public int ItemType => ItemTypeMask;

        public bool AveragesOfAll => Mode == SensorQueryMode.Average;
        public bool RequestInteractionSlot => Mode == SensorQueryMode.InteractionSlot;
    }
    
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SensedAgentQueryData
    {
        private const int ModeFlagMask = 0x1FE; // bits 1-8: SensorQueryMode
        private const int PerceivedPowerAggShift = 9;
        private const int PerceivedPowerAggMask = 0x3 << PerceivedPowerAggShift; // bits 9-10
        private const int IncludeFriendsMask = 1 << 11;
        private const int IncludeNeutralsMask = 1 << 12;
        private const int IncludeEnemiesMask = 1 << 13;

        public CharacterFactionTag FactionMask;
        public int AgentFaction;
        private int _flags;
        public bool InLineOfSight
        {
            get => (_flags & 0x1) != 0;
            set
            {
                if (value)
                    _flags |= 0x1;
                else
                    _flags &= ~0x1;
            }
        }
        public SensorQueryMode Mode
        {
            get => (SensorQueryMode)((_flags >> 1) & 0xFF);
            set
            {
                _flags = (_flags & ~ModeFlagMask) | (((int)value & 0xFF) << 1);
            }
        }

        /// <summary>
        /// Used when <see cref="AveragesOfAll"/> is true: aggregate perceived power as mean or max over selected agents.
        /// </summary>
        public PerceivedPowerAggregationMode PerceivedPowerAggregation
        {
            get => (PerceivedPowerAggregationMode)((_flags >> PerceivedPowerAggShift) & 0x3);
            set => _flags = (_flags & ~PerceivedPowerAggMask) | (((int)value & 0x3) << PerceivedPowerAggShift);
        }

        public bool IncludeFriends
        {
            get => (_flags & IncludeFriendsMask) != 0;
            set
            {
                if (value)
                    _flags |= IncludeFriendsMask;
                else
                    _flags &= ~IncludeFriendsMask;
            }
        }

        public bool IncludeNeutrals
        {
            get => (_flags & IncludeNeutralsMask) != 0;
            set
            {
                if (value)
                    _flags |= IncludeNeutralsMask;
                else
                    _flags &= ~IncludeNeutralsMask;
            }
        }

        public bool IncludeEnemies
        {
            get => (_flags & IncludeEnemiesMask) != 0;
            set
            {
                if (value)
                    _flags |= IncludeEnemiesMask;
                else
                    _flags &= ~IncludeEnemiesMask;
            }
        }
   
        public InteractionType InteractionType;
        public NotificationType NotificationFilter;
        /// <summary>When nonzero, keep only agents trespassing in these zones: occupied &amp; mask &amp; ~allowed.</summary>
        public uint TrespassZoneMask;
        /// <summary>Maximum search radius. Zero or negative uses <see cref="DefaultMaxRange"/>.</summary>
        public float MaxRange;

        public const float DefaultMaxRange = 1000f;
        public float ResolvedMaxRange => MaxRange > 0f ? MaxRange : DefaultMaxRange;

        public bool AveragesOfAll => Mode == SensorQueryMode.Average;
        public bool RequestInteractionSlot => Mode == SensorQueryMode.InteractionSlot;
        public bool RequestNotification => Mode == SensorQueryMode.Notification;

        static SensedAgentQueryData()
        {
            if (UnsafeUtility.SizeOf<SensedAgentQueryData>() > 64)
                throw new InvalidOperationException(
                    $"SensedAgentQueryData exceeds float4x4 pack limit ({UnsafeUtility.SizeOf<SensedAgentQueryData>()} bytes).");
        }
    }
    
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct PositioningQueryData
    {
        public PositionType Type;
        public float2 TemperatureRange;
    }
    
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SelfStatsQueryData
    {
        public StatsType Type;
        /// <summary>Used when <see cref="Type"/> is <see cref="StatsType.ActuatorState"/>.</summary>
        public int ActionVariant;
    }

    
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ThreatAdvertisementQueryData
    {
        public ThreatType Type;
        public float AdvertisementReadingRange;
    }
    
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ReservedSlotQueryData
    {
        public InteractionType Filter; // None = any type
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct AttackStateQueryData
    {
        public AttackType Type;
    }

    /// <summary>
    /// Exact <see cref="AI.Schedule.SchedulePathNameHasher"/> value for lookup in baked <see cref="AI.Schedule.ScheduleBlob"/>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ScheduleQueryData
    {
        public uint PathNameHash;
    }

    /// <summary>
    /// Resolve a single step on a baked schedule path by path name hash and step index.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SchedulePointQueryData
    {
        public uint PathNameHash;
        public int StepIndex;
    }

    /// <summary>
    /// Persistent memory over a referenced sensed-agent query. The referenced query is identified by its
    /// position in the per-entity query buffer (<see cref="SensedAgentQueryIndex"/>); the baker always places
    /// memory queries after every regular query so that index is already evaluated this tick.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct SensedAgentMemoryQueryData
    {
        /// <summary>Sentinel used when the referenced sensed-agent query could not be resolved at bake time.</summary>
        public const ushort InvalidSensedAgentQueryIndex = ushort.MaxValue;

        /// <summary>Buffer index of the referenced sensed-agent query whose result feeds this memory.</summary>
        public ushort SensedAgentQueryIndex;

        /// <summary>How fast perception rises toward 1 per second while the agent is visible (scaled by distance).</summary>
        public float PerceptionGainRate;

        /// <summary>Distance at which the perception gain reaches zero; closer agents raise perception faster.</summary>
        public float PerceptionGainRange;

        /// <summary>How fast perception decays per second while the agent is no longer visible.</summary>
        public float PerceptionDecayRate;

        public bool HasValidReference => SensedAgentQueryIndex != InvalidSensedAgentQueryIndex;
    }

    /// <summary>
    /// Tests whether the agent's personal memory ring buffer satisfies baked should/should-not rules (MatchAll).
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct PersonalMemoryMatchQueryData
    {
        public const int MaxRules = 8;

        public byte RuleCount;
        public int MemoryTypeId0;
        public int MemoryTypeId1;
        public int MemoryTypeId2;
        public int MemoryTypeId3;
        public int MemoryTypeId4;
        public int MemoryTypeId5;
        public int MemoryTypeId6;
        public int MemoryTypeId7;
        public byte PresenceFlags;

        static PersonalMemoryMatchQueryData()
        {
            if (UnsafeUtility.SizeOf<PersonalMemoryMatchQueryData>() > 64)
            {
                throw new InvalidOperationException(
                    $"PersonalMemoryMatchQueryData exceeds float4x4 pack limit ({UnsafeUtility.SizeOf<PersonalMemoryMatchQueryData>()} bytes).");
            }
        }

        public readonly int GetMemoryTypeId(int index)
        {
            return index switch
            {
                0 => MemoryTypeId0,
                1 => MemoryTypeId1,
                2 => MemoryTypeId2,
                3 => MemoryTypeId3,
                4 => MemoryTypeId4,
                5 => MemoryTypeId5,
                6 => MemoryTypeId6,
                7 => MemoryTypeId7,
                _ => 0,
            };
        }

        public readonly bool GetMustBePresent(int index) => (PresenceFlags & (1 << index)) != 0;
    }

    #endregion
    
    [StructLayout(LayoutKind.Explicit)]
    public struct UtilityAIQuery : IEquatable<UtilityAIQuery>
    {

        [FieldOffset(0)]
        public readonly UtilityAIQueryType Type;

        [FieldOffset(16)]
        public readonly float4x4 Packed;

        [FieldOffset(16)]
        private readonly uint4x4 PackedBits;

        public UtilityAIQuery(UtilityAIQueryType type, float4x4 packed)
        {
            this = default; 
        
            Type = type;
            Packed = packed; 
        }

        public bool Equals(UtilityAIQuery other) => Type == other.Type && PackedBits.Equals(other.PackedBits);
        public override bool Equals(object obj) => obj is UtilityAIQuery other && Equals(other);

        public override int GetHashCode() => HashCode.Combine((int)Type, PackedBits);

        public static bool operator ==(UtilityAIQuery left, UtilityAIQuery right) => left.Equals(right);
        public static bool operator !=(UtilityAIQuery left, UtilityAIQuery right) => !left.Equals(right);
    }

    public enum UtilityAIQueryType : byte
    {
        None,
        SelfStats,
        Inventory,
        Equipment,
        SensedItem,
        SensedAgent,
        Positioning,
        ThreatAdvertisement,
        MyReservedSlot,
        CombatStats,
        /// <summary>Spatial search over <see cref="AIRuntimeDataModels.Workpost"/> entities via the workpost KD-tree.</summary>
        Workpost,
        /// <summary>Resolve a path by exact name hash against the baked <see cref="AI.Schedule.ScheduleBlob"/> singleton.</summary>
        Schedule,
        /// <summary>Resolve a single step on a baked schedule path by path name hash and step index.</summary>
        SchedulePoint,
        /// <summary>Persistent memory over a referenced sensed-agent query. Always baked after every other query.</summary>
        SensedAgentMemory,
        /// <summary>MatchAll test over the agent's personal memory ring buffer.</summary>
        PersonalMemoryMatch,
        /// <summary>Mechanism state or interaction slot by mechanism id (+ slot id hash in slot mode).</summary>
        Mechanism,
    }

    public enum AdvertisementType : byte
    {
        // Select the threat with highest threat value
        Threat,
    }
    
    public enum UtilityAIResultType : byte
    {
        None = 0,
        
        // Self
        SurvivalStats,
        EnvironmentalStats,
        PsychologicalStats,
        
        // Inventory / Equipment (shared)
        ItemContainerResult,

        // Items
        ClosestItem,
        AverageItem,

        // Agents
        ClosestAgent,
        AverageAgent,
        InteractionSlot,

        // Positioning
        Position,
        
        // Future-proofing
        HeatmapValue,
        PathScore,
        EmotionalResponse,

        // Advertisement
        RadialSweepThreat,
        AOEThreat,
        ThrustThreat,

        // Notification
        Notification,

        // Workposts
        Workpost,

        // Schedule (baked blob singleton)
        Schedule,

        // Single schedule step resolved from baked blob
        ScheduleStep,

        // Persistent sensed-agent memory
        SensedAgentMemory,

        // Personal memory ring buffer match
        PersonalMemoryMatch,

        // Self actuator execution state
        ActuatorState,

        // Self modular movement state
        MovementState,

        // Mechanism
        Mechanism,
        MechanismInteractionSlot,
    }
    
    public interface IUtilityAIQueryView
    {
        UtilityAIQuery ToQuery();
    }
}