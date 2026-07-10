using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Character.ModularStates
{
    public static class ExternalCharacterForcesUtilities
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddForce(ref ExternalCharacterForces forces, float3 force)
        {
            forces.TotalForce += force;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddImpulse(ref ExternalCharacterForces forces, float3 impulse)
        {
            forces.TotalImpulse += impulse;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 GetVelocityDelta(in ExternalCharacterForces forces, float deltaTime, float groundedForceFriction = 0f)
        {
            float3 totalForce = forces.TotalForce;
            if (groundedForceFriction > 0f)
            {
                float frictionFactor = math.clamp(1f - (groundedForceFriction * deltaTime), 0f, 1f);
                totalForce *= frictionFactor;
            }

            return forces.TotalImpulse + (totalForce * deltaTime);
        }
    }
}
