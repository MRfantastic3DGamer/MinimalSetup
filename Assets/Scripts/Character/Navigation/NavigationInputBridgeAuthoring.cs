using Unity.Entities;
using UnityEngine;

namespace Character.Navigation
{
    /// <summary>
    /// Bridges Project Dawn navigation output to character locomotion input.
    /// Bridge settings are constant for demo purposes.
    /// Source prefab: Agent Actions/Assets/Imports/characters/servers_manager.prefab
    /// </summary>
    [AddComponentMenu("Character/Navigation Input Bridge")]
    public class NavigationInputBridgeAuthoring : MonoBehaviour
    {
        const bool IsEnabled = true;
        const float SpeedMultiplier = 1f;
        const float MinForceThreshold = 0.01f;
        const bool NormalizeOutput = false;
        const bool AddNavigationTagValue = true;

        public NavigationInputBridgeComponent GetComponentData()
        {
            return new NavigationInputBridgeComponent
            {
                IsEnabled = IsEnabled,
                SpeedMultiplier = SpeedMultiplier,
                MinForceThreshold = MinForceThreshold,
                NormalizeOutput = NormalizeOutput,
            };
        }

        public bool AddNavigationTag => AddNavigationTagValue;

        private class Baker : Baker<NavigationInputBridgeAuthoring>
        {
            public override void Bake(NavigationInputBridgeAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, authoring.GetComponentData());

                if (authoring.AddNavigationTag)
                {
                    AddComponent<NavigationDrivenCharacterTag>(entity);
                }
            }
        }
    }
}
