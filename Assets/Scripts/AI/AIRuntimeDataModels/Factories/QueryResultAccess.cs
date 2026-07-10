using System.Runtime.CompilerServices;
using AI.AIRuntimeDataModels;
using Unity.Burst;
using Unity.Entities;

namespace AI.DataModels
{
    [BurstCompile]
    public static class QueryResultAccess
    {
        [BurstCompile]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryGetResult(
            in DynamicBuffer<QueryResultBufferElement> queryResults,
            ushort queryIndex,
            out UtilityAIQueryResult result)
        {
            if (queryIndex == ActuatorQueryBinding.InvalidQueryDefinitionIndex ||
                queryIndex >= queryResults.Length)
            {
                result = default;
                return false;
            }

            result = queryResults[queryIndex].Result;
            return result.ResultType != UtilityAIResultType.None;
        }
    }
}
