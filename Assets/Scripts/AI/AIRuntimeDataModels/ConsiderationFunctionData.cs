using System;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    public enum ConsiderationType : byte 
    { 
        Linear, Square, Inverse, Step, Sigmoid, Logit, Exponential, Normal, Sine, Bounce 
    }

    public enum ConsiderationMode : byte { Scalar, VectorMagnitude, Boolean, VectorDistance }

    [Serializable]
    public readonly struct ConsiderationFunctionData
    {
        public readonly ConsiderationMode Mode;
        public readonly ConsiderationType Type;
        public readonly bool Invert;
    
        public readonly float M;  
        public readonly float K;  
        public readonly float Bx; 
        public readonly float By; 
    
        public readonly float3 TargetReference;

        public ConsiderationFunctionData(ConsiderationMode mode, ConsiderationType type, bool invert, float m, float k, float by, float bx, float3 targetReference)
        {
            Mode = mode;
            Type = type;
            Invert = invert;
            M = m;
            K = k;
            By = by;
            Bx = bx;
            TargetReference = targetReference;
        }

        public float Evaluate(UtilityAIValue input)
        {
            float scalar = 0f;

            // 1. Normalize Input
            switch (Mode)
            {
                case ConsiderationMode.Scalar:
                    scalar = input.FloatValue;
                    break;
                case ConsiderationMode.VectorMagnitude:
                    scalar = math.length(input.Float3Value);
                    break;
                case ConsiderationMode.VectorDistance:
                    scalar = math.distance(input.Float3Value, TargetReference);
                    break;
                case ConsiderationMode.Boolean:
                    scalar = input.FloatValue; 
                    break;
            }

            // 2. Calculate Raw Curve
            float result = CurveMaths(scalar);

            // 3. Apply Inversion (Flip)
            return Invert ? 1.0f - result : result;
        }

        public float CurveMaths(float x)
        {
            switch (Type)
            {
                case ConsiderationType.Linear:
                    return (x + Bx) * M + By;
                case ConsiderationType.Square:
                    return (math.pow(x + Bx, K) * M) + By;
                case ConsiderationType.Inverse:
                    return 1.0f - (((x + Bx) * M) + By);
                case ConsiderationType.Step:
                    return (x + Bx) > K ? 1f : 0f;
                case ConsiderationType.Sigmoid:
                    float e = math.exp(-K * (x - Bx));
                    return (1f / (1f + e)) * M + By;
                case ConsiderationType.Logit:
                    float v = math.max(0.0001f, x + Bx);
                    return (math.log(v) / math.log(K)) * M + By;
                case ConsiderationType.Exponential:
                    return (M * math.pow(math.abs(x + Bx), K)) + By;
                case ConsiderationType.Normal:
                    float num = x - Bx;
                    float denom = math.max(0.0001f, K); 
                    float power = -0.5f * math.pow(num / denom, 2);
                    return (math.exp(power) * M) + By;
                case ConsiderationType.Sine:
                    return (math.sin(x * K + Bx) * 0.5f + 0.5f) * M + By;
                case ConsiderationType.Bounce:
                    return math.abs(math.sin(x * K + Bx)) * M + By;
                default:
                    return x;
            }
        }
    }
}