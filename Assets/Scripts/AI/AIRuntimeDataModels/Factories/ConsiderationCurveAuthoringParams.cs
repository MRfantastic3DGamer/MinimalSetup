using Unity.Mathematics;

namespace AI.AIRuntimeDataModels.Factories
{
    public struct ConsiderationCurveAuthoringParams
    {
        public ConsiderationMode Mode;
        public ConsiderationType Type;
        public bool InvertResult;
        public float Slope;
        public float OffsetX;
        public float OffsetY;
        public float Exponent;
        public float Threshold;
        public float SigmoidSteepness;
        public float SigmoidMidpoint;
        public float PeakPosition;
        public float BellWidth;
        public float PeakHeight;
        public float Frequency;
        public float Phase;
        public float3 TargetReference;
    }
}
