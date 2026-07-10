using Unity.Entities;

namespace Character.ModularStates
{
    public struct RagdollStateVariables : IComponentData
    {
        public byte EnteredFromTag;
    }
}
