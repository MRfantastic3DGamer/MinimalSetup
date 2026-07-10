using System;
using AI.DataModels;

namespace AI.AIRuntimeDataModels
{
    public static class UtilityAIQueryExtensions
    {
        public static T As<T>(this UtilityAIQuery q, UtilityAIQueryType expectedType) where T : unmanaged
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (q.Type != expectedType) 
                throw new InvalidOperationException($"Type Mismatch! Expected {expectedType}, got {q.Type}");
#endif
            return DataLayoutUtils.Unpack<T>(q.Packed);
        }
        
        public static T AsUnsafe<T>(this UtilityAIQuery q) where T : unmanaged
        {
            return DataLayoutUtils.Unpack<T>(q.Packed);
        }
    }
}