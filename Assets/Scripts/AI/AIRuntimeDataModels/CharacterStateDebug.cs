using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    public struct CharacterStateDebug : IComponentData
    {
        public bool ShowStateLabel;
        public bool ShowVelocity;
        public bool ShowGroundCheck;
    }
}