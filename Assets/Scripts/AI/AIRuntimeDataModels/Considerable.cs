using Unity.Entities;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    public readonly struct Considerable
    {
        public readonly float DefaultValue;
        public readonly UtilityAIValue MinValue;
        public readonly UtilityAIValue MaxValue;
        public readonly ushort QueryIndex;
        public readonly UtilityAIResultField Field;
        
        public Considerable(float defaultValue,
            ushort queryIndex,
            UtilityAIResultField field,
            UtilityAIValue maxValue,
            UtilityAIValue minValue = default)
        {
            DefaultValue = defaultValue;
            QueryIndex = queryIndex;
            Field = field;
            MinValue = minValue;
            MaxValue = maxValue;
        }
        
        public float Consider(
            in DynamicBuffer<QueryResultBufferElement> queryResults,
            ConsiderationFunctionData considerationFunction)
        {
            var result = queryResults[QueryIndex].Result;

            var res = UtilityAIResultFieldReader.ReadField(Field, result);
            var normalized = res.Normalize(MinValue, MaxValue);
            return math.clamp(considerationFunction.Evaluate(normalized), 0f, 1f);
        }
    }
}