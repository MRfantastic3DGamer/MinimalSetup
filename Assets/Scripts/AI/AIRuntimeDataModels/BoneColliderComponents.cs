using Unity.Entities;

namespace Combat
{
    public struct AttackColliderRuntimeState : IComponentData
    {
        public bool HitboxesEnabled;
        public float HitPower;
        public float HitCooldown;
        public bool AllowFriendlyFire;
        public bool CooldownPerAttackInstance;
        public int ActiveAttackInstanceId;
        public int LastIssuedAttackInstanceId;
    }

    [InternalBufferCapacity(8)]
    public struct AttackHitHistoryElement : IBufferElementData
    {
        public Entity TargetEntity;
        public byte SourceColliderSlot;
        public byte TargetColliderSlot;
        public int AttackInstanceId;
        public double LastHitTime;
    }

    public struct PendingDamage : IBufferElementData
    {
        public Entity SourceEntity;
        public float Damage;
    }

    public struct BoneProxyLink : ICleanupComponentData
    {
        public Entity ProxyEntity;
    }

    /// <summary>
    /// Placed on each bone collider physics entity.  Links back to the
    /// owning character entity and carries combat metadata.
    /// </summary>
    public struct BoneColliderTag : IComponentData
    {
        public Entity CharacterEntity;
        public int BoneId;
        public bool IsHitBox;
        public bool IsEnabled;
        public float Multiplier;
    }

    /// <summary>
    /// Buffer on the character entity that tracks all spawned bone collider entities.
    /// Index-aligned with the capsule list stored on <c>PresentationBridge</c>.
    /// </summary>
    [InternalBufferCapacity(8)]
    public struct BoneColliderChild : IBufferElementData
    {
        public Entity ColliderEntity;
    }
}
