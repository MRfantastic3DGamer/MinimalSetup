using Unity.Entities;
using Unity.Mathematics;

namespace Combat
{
    public struct WorldCapsuleCollider
    {
        public float3 WorldPosition;
        public quaternion WorldRotation;
        public float Radius;
        public float Height;
    }

    public struct CombatHitElement : IBufferElementData
    {
        public Entity AttackerEntity;
        public int AttackingBoneId;
        public int AttackId;
        public float Damage;
        public float3 HitPosition;
        public float3 HitNormal;
        public double HitLifeEndTime;
    }

    public static class CombatPhysicsCategories
    {
        public const uint HitBox  = 1u << 10;
        public const uint HurtBox = 1u << 11;
    }
}