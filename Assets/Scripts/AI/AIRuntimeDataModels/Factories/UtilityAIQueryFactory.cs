using System;
using AI.Schedule;
using Item;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels.Factories
{
    public static class UtilityAIQueryFactory
    {
        public static UtilityAIQuery FromItemContainer(in ItemContainerQueryData data, UtilityAIQueryType queryType)
        {
            return new UtilityAIQuery(queryType, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromInventory(uint itemTypeId = 0, uint categoryMask = 0)
        {
            var data = new ItemContainerQueryData
            {
                ItemTypeId = itemTypeId,
                CategoryMask = categoryMask,
            };
            return FromItemContainer(in data, UtilityAIQueryType.Inventory);
        }

        public static UtilityAIQuery FromEquipment(
            uint itemTypeId = 0,
            uint categoryMask = 0,
            byte boneTypeId = 0)
        {
            var data = new ItemContainerQueryData
            {
                ItemTypeId = itemTypeId,
                CategoryMask = categoryMask,
            };
            data.BoneTypeId = boneTypeId;
            return FromItemContainer(in data, UtilityAIQueryType.Equipment);
        }

        [Obsolete("Mode is ignored; use FromInventory(itemTypeId, categoryMask).")]
        public static UtilityAIQuery FromInventory(uint itemTypeId, uint categoryMask, ItemContainerQueryMode mode) =>
            FromInventory(itemTypeId, categoryMask);

        [Obsolete("Mode is ignored; use FromEquipment(itemTypeId, categoryMask, boneTypeId).")]
        public static UtilityAIQuery FromEquipment(
            uint itemTypeId,
            uint categoryMask,
            ItemContainerQueryMode mode,
            byte boneTypeId = 0) =>
            FromEquipment(itemTypeId, categoryMask, boneTypeId);

        public static UtilityAIQuery FromSensedItem(
            int itemType,
            bool los,
            SensorQueryMode mode,
            InteractionType interactionType = InteractionType.None)
        {
            var data = new SensedItemQueryData
            {
                ItemTypeMask = itemType,
                InLineOfSight = los,
                Mode = mode,
                InteractionType = interactionType,
            };
            return new UtilityAIQuery(UtilityAIQueryType.SensedItem, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromSensedAgent(
            CharacterFactionTag factionMask,
            int agentFaction,
            bool los,
            SensorQueryMode mode,
            InteractionType interactionType = InteractionType.None,
            NotificationType notificationFilter = NotificationType.None,
            PerceivedPowerAggregationMode perceivedPowerAggregation = PerceivedPowerAggregationMode.Average,
            bool includeFriends = false,
            bool includeNeutrals = false,
            bool includeEnemies = false,
            uint trespassZoneMask = 0,
            float maxRange = 0f)
        {
            var data = new SensedAgentQueryData
            {
                FactionMask = factionMask,
                AgentFaction = agentFaction,
                InLineOfSight = los,
                Mode = mode,
                PerceivedPowerAggregation = perceivedPowerAggregation,
                IncludeFriends = includeFriends,
                IncludeNeutrals = includeNeutrals,
                IncludeEnemies = includeEnemies,
                InteractionType = interactionType,
                NotificationFilter = notificationFilter,
                TrespassZoneMask = trespassZoneMask,
                MaxRange = maxRange,
            };
            return new UtilityAIQuery(UtilityAIQueryType.SensedAgent, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromPositioning(PositionType type, float2 temperatureRange)
        {
            var data = new PositioningQueryData { Type = type, TemperatureRange = temperatureRange };
            return new UtilityAIQuery(UtilityAIQueryType.Positioning, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromSelfStats(
            StatsType type,
            int actionVariant = ActionCatalogConstants.NoActionVariant)
        {
            var data = new SelfStatsQueryData { Type = type, ActionVariant = actionVariant };
            return new UtilityAIQuery(UtilityAIQueryType.SelfStats, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromThreatAdvertisements(float range, ThreatType threatType)
        {
            var data = new ThreatAdvertisementQueryData
            {
                Type = threatType,
                AdvertisementReadingRange = range
            };
            return new UtilityAIQuery(UtilityAIQueryType.ThreatAdvertisement, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromMyReservedSlot(InteractionType filter = InteractionType.None)
        {
            var data = new ReservedSlotQueryData { Filter = filter };
            return new UtilityAIQuery(UtilityAIQueryType.MyReservedSlot, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromWorkpost(
            WorkpostType typeFilter = WorkpostType.None,
            int variantFilter = -1,
            float minPriority = -1000f,
            float maxRange = 0f,
            bool unassignedOnly = true)
        {
            var data = new WorkpostQueryData
            {
                TypeFilter = typeFilter,
                VariantFilter = variantFilter,
                MinPriority = minPriority,
                MaxRange = maxRange,
                UnassignedOnly = (byte)(unassignedOnly ? 1 : 0)
            };
            return new UtilityAIQuery(UtilityAIQueryType.Workpost, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromWorkpostBitIndex(
            int typeFilterBitIndex,
            int variantFilter = -1,
            float minPriority = -1000f,
            float maxRange = 0f,
            bool unassignedOnly = true)
        {
            WorkpostType typeFilter = WorkpostType.None;
            if (typeFilterBitIndex >= 0)
            {
                typeFilter = (WorkpostType)(1u << typeFilterBitIndex);
            }

            return FromWorkpost(typeFilter, variantFilter, minPriority, maxRange, unassignedOnly);
        }

        public static UtilityAIQuery FromSchedule(uint pathNameHash)
        {
            var data = new ScheduleQueryData { PathNameHash = pathNameHash };
            return new UtilityAIQuery(UtilityAIQueryType.Schedule, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromSchedulePathName(string pathName)
        {
            return FromSchedule(NameStringHasher.Compute(pathName));
        }

        public static UtilityAIQuery FromSchedulePoint(uint pathNameHash, int stepIndex)
        {
            var data = new SchedulePointQueryData
            {
                PathNameHash = pathNameHash,
                StepIndex = stepIndex,
            };
            return new UtilityAIQuery(UtilityAIQueryType.SchedulePoint, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromSchedulePointPathName(string pathName, int stepIndex)
        {
            return FromSchedulePoint(NameStringHasher.Compute(pathName), stepIndex);
        }

        public static UtilityAIQuery FromMechanismState(string mechanismId)
        {
            uint hash = NameStringHasher.Compute(mechanismId);
            if (hash == NameStringHasher.EmptyName)
            {
                hash = 1u;
            }

            var data = new MechanismQueryData
            {
                MechanismIdHash = hash,
                Mode = MechanismQueryMode.MechanismState,
            };
            return new UtilityAIQuery(UtilityAIQueryType.Mechanism, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromMechanismInteractionSlot(
            string mechanismId,
            string slotId,
            InteractionType typeFilter = InteractionType.Switch,
            bool inLineOfSight = false)
        {
            uint mechanismHash = NameStringHasher.Compute(mechanismId);
            if (mechanismHash == NameStringHasher.EmptyName)
            {
                mechanismHash = 1u;
            }

            uint slotHash = NameStringHasher.Compute(slotId);
            if (slotHash == NameStringHasher.EmptyName)
            {
                slotHash = 1u;
            }

            var data = new MechanismQueryData
            {
                MechanismIdHash = mechanismHash,
                Mode = MechanismQueryMode.InteractionSlot,
                SlotIdHash = slotHash,
                TypeFilter = typeFilter,
                InLineOfSight = inLineOfSight,
            };
            return new UtilityAIQuery(UtilityAIQueryType.Mechanism, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromSensedAgentMemory(
            ushort sensedAgentQueryIndex,
            float perceptionGainRate,
            float perceptionGainRange,
            float perceptionDecayRate)
        {
            var data = new SensedAgentMemoryQueryData
            {
                SensedAgentQueryIndex = sensedAgentQueryIndex,
                PerceptionGainRate = perceptionGainRate,
                PerceptionGainRange = perceptionGainRange,
                PerceptionDecayRate = perceptionDecayRate,
            };
            return new UtilityAIQuery(UtilityAIQueryType.SensedAgentMemory, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery FromPersonalMemoryMatch(ReadOnlySpan<PersonalMemoryMatchRuleSpec> rules)
        {
            var data = new PersonalMemoryMatchQueryData();
            if (rules.Length == 0)
            {
                return new UtilityAIQuery(UtilityAIQueryType.PersonalMemoryMatch, DataLayoutUtils.Pack(data));
            }

            int count = rules.Length > PersonalMemoryMatchQueryData.MaxRules
                ? PersonalMemoryMatchQueryData.MaxRules
                : rules.Length;
            data.RuleCount = (byte)count;

            byte presenceFlags = 0;
            for (int i = 0; i < count; i++)
            {
                var rule = rules[i];
                int id = rule.MemoryTypeId;
                switch (i)
                {
                    case 0: data.MemoryTypeId0 = id; break;
                    case 1: data.MemoryTypeId1 = id; break;
                    case 2: data.MemoryTypeId2 = id; break;
                    case 3: data.MemoryTypeId3 = id; break;
                    case 4: data.MemoryTypeId4 = id; break;
                    case 5: data.MemoryTypeId5 = id; break;
                    case 6: data.MemoryTypeId6 = id; break;
                    case 7: data.MemoryTypeId7 = id; break;
                }

                if (rule.MustBePresent)
                {
                    presenceFlags |= (byte)(1 << i);
                }
            }

            data.PresenceFlags = presenceFlags;
            return new UtilityAIQuery(UtilityAIQueryType.PersonalMemoryMatch, DataLayoutUtils.Pack(data));
        }

        public static UtilityAIQuery None => new UtilityAIQuery(UtilityAIQueryType.None, float4x4.zero);
    }
}
