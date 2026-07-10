using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Resolves stable 64-bit entity identity and <see cref="Entity"/> handles from pooled query results.
    /// Uses index+version packing instead of <see cref="Entity.Index"/> alone.
    /// </summary>
    public static class EntityQueryResultUtility
    {
        public static ulong PackEntityId(Entity entity)
        {
            if (entity == Entity.Null)
            {
                return 0UL;
            }

            return unchecked((ulong)(uint)entity.Index | ((ulong)(uint)entity.Version << 32));
        }

        public static Entity UnpackEntity(ulong entityId)
        {
            if (entityId == 0UL)
            {
                return Entity.Null;
            }

            return new Entity
            {
                Index = (int)(entityId & 0xFFFFFFFFUL),
                Version = (int)(entityId >> 32),
            };
        }

        public static bool TryGetEntity(in UtilityAIQueryResult result, out Entity entity)
        {
            entity = Entity.Null;

            switch (result.ResultType)
            {
                case UtilityAIResultType.ClosestAgent:
                    entity = result.AsUnsafe<ClosestAgentData>().Entity;
                    return entity != Entity.Null;

                case UtilityAIResultType.ClosestItem:
                    entity = result.AsUnsafe<ClosestItemData>().Entity;
                    return entity != Entity.Null;

                case UtilityAIResultType.InteractionSlot:
                    entity = result.AsUnsafe<InteractionSlotData>().InteractableEntity;
                    return entity != Entity.Null;

                case UtilityAIResultType.MechanismInteractionSlot:
                    entity = result.AsUnsafe<MechanismInteractionSlotResultData>().InteractableEntity;
                    return entity != Entity.Null;

                case UtilityAIResultType.Mechanism:
                {
                    var mechanism = result.AsUnsafe<MechanismResultData>();
                    if (!mechanism.IsValid)
                    {
                        return false;
                    }

                    entity = mechanism.MechanismRootEntity;
                    return entity != Entity.Null;
                }

                case UtilityAIResultType.Workpost:
                {
                    var workpost = result.AsUnsafe<WorkpostResultData>();
                    if (!workpost.HasWorkpost)
                    {
                        return false;
                    }

                    entity = workpost.WorkPostEntity;
                    return entity != Entity.Null;
                }

                case UtilityAIResultType.SensedAgentMemory:
                    entity = result.AsUnsafe<SensedAgentMemoryResultData>().RememberedAgent;
                    return entity != Entity.Null;

                case UtilityAIResultType.ScheduleStep:
                {
                    var stepResult = result.AsUnsafe<ScheduleStepResultData>();
                    if (!stepResult.HasStep || stepResult.ParentEntity == Entity.Null)
                    {
                        return false;
                    }

                    entity = stepResult.ParentEntity;
                    return true;
                }

                case UtilityAIResultType.Notification:
                {
                    var notification = result.AsUnsafe<NotificationResultData>();
                    if (notification.type != NotificationType.HelpRequest)
                    {
                        return false;
                    }

                    entity = notification.HelpRequestData.ThreateningEntity;
                    return entity != Entity.Null;
                }

                default:
                    return false;
            }
        }

        public static bool TryGetEntityId(in UtilityAIQueryResult result, out ulong entityId)
        {
            entityId = 0UL;
            if (!TryGetEntity(in result, out Entity entity))
            {
                return false;
            }

            entityId = PackEntityId(entity);
            return true;
        }
    }
}
