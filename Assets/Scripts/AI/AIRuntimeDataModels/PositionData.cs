using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    public readonly struct PositionData
    {
        public readonly float3 Position;
        public readonly float ForwardAngle;
        public readonly float3 Speed;

        public PositionData(float3 position, float forwardAngle, float3 speed)
        {
            this.Position = position;
            this.ForwardAngle = forwardAngle;
            this.Speed = speed;
        }
    }
}