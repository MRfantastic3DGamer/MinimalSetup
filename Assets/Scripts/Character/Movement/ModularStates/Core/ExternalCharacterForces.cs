using Unity.Entities;
using Unity.Mathematics;

namespace Character.ModularStates
{
    public struct ExternalCharacterForces : IComponentData
    {
        public float3 TotalForce;
        public float3 TotalImpulse;
    }
}
