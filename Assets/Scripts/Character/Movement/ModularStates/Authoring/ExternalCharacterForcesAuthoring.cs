using System;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Character.ModularStates.Authoring
{
    [Obsolete("Use CharacterData.Humanoid initial external force settings instead.")]
    [AddComponentMenu("Character/Legacy/External Character Forces Authoring (Deprecated)")]
    public class ExternalCharacterForcesAuthoring : MonoBehaviour
    {
        [Tooltip("Continuous force applied during the first simulation step.")]
        public float3 InitialForce;

        [Tooltip("Instant impulse applied during the first simulation step.")]
        public float3 InitialImpulse;

        class Baker : Baker<ExternalCharacterForcesAuthoring>
        {
            public override void Bake(ExternalCharacterForcesAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, new ExternalCharacterForces
                {
                    TotalForce = authoring.InitialForce,
                    TotalImpulse = authoring.InitialImpulse
                });
            }
        }
    }
}
