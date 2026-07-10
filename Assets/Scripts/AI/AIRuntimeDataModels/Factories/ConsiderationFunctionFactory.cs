namespace AI.AIRuntimeDataModels.Factories
{
    public static class ConsiderationFunctionFactory
    {
        public static ConsiderationFunctionData Create(in ConsiderationCurveAuthoringParams p)
        {
            float m = 1, k = 1, bx = 0, by = 0;

            switch (p.Type)
            {
                case ConsiderationType.Linear:
                case ConsiderationType.Inverse:
                    m = p.Slope;
                    bx = p.OffsetX;
                    by = p.OffsetY;
                    break;
                case ConsiderationType.Square:
                case ConsiderationType.Exponential:
                    m = p.Slope;
                    k = p.Exponent;
                    bx = p.OffsetX;
                    by = p.OffsetY;
                    break;
                case ConsiderationType.Logit:
                    m = p.Slope;
                    k = p.Exponent;
                    bx = p.OffsetX;
                    by = p.OffsetY;
                    break;
                case ConsiderationType.Step:
                    k = p.Threshold;
                    bx = p.OffsetX;
                    break;
                case ConsiderationType.Sigmoid:
                    m = 1f;
                    k = p.SigmoidSteepness;
                    bx = p.SigmoidMidpoint;
                    by = 0f;
                    break;
                case ConsiderationType.Normal:
                    m = p.PeakHeight;
                    k = p.BellWidth;
                    bx = p.PeakPosition;
                    by = 0f;
                    break;
                case ConsiderationType.Sine:
                case ConsiderationType.Bounce:
                    m = 1f;
                    k = p.Frequency;
                    bx = p.Phase;
                    by = 0f;
                    break;
            }

            return new ConsiderationFunctionData(
                p.Mode,
                p.Type,
                p.InvertResult,
                m,
                k,
                by,
                bx,
                p.TargetReference);
        }
    }
}
