using AI.AIRuntimeDataModels;
using Unity.Entities;
using UnityEngine;

namespace Character.ModularStates.Authoring
{
    public class CharacterStateDebugAuthoring : MonoBehaviour
    {
        public bool ShowStateLabel = true;
        public bool ShowVelocity = true;
        public bool ShowGroundCheck = true;

        private EntityManager _entityManager;

        private void Update()
        {
            // Debug logic moved to system
        }

        class Baker : Baker<CharacterStateDebugAuthoring>
        {
            public override void Bake(CharacterStateDebugAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, new CharacterStateDebug
                {
                    ShowStateLabel = authoring.ShowStateLabel,
                    ShowVelocity = authoring.ShowVelocity,
                    ShowGroundCheck = authoring.ShowGroundCheck
                });
            }
        }
    }
}
