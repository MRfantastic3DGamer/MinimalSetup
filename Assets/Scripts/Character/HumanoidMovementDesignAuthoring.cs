using AI.AIRuntimeDataModels;
using Character.Movement;
using Unity.Entities;
using UnityEngine;

namespace Character
{
    /// <summary>
    /// Bakes humanoid locomotion for the minimal nav-link repro.
    /// Movement tuning values are constant for demo purposes (see <see cref="HumanoidMovementDesignDemoDefaults"/>).
    /// Source prefab: Agent Actions/Assets/Imports/characters/servers_manager.prefab
    /// </summary>
    [AddComponentMenu("Character/Humanoid Movement Design")]
    public class HumanoidMovementDesignAuthoring : MonoBehaviour
    {
        public bool BakeModularStates => HumanoidMovementDesignDemoDefaults.BakeModularStates;

        public class Baker : Baker<HumanoidMovementDesignAuthoring>
        {
            public override void Bake(HumanoidMovementDesignAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                HumanoidMovementDesign humanoidDesign = HumanoidMovementDesignDemoDefaults.Create();

                if (HumanoidMovementDesignDemoDefaults.BakeModularStates)
                {
                    HumanoidMovementBakeUtility.BakeHumanoidCharacterStates(this, authoring, humanoidDesign);
                }

                if (authoring.GetComponent<ICharacterBrainBakeSource>() != null)
                {
                    return;
                }

                BlobAssetReference<CharacterDataBlob> characterDataBlob =
                    HumanoidMovementBakeUtility.BuildMovementOnlyCharacterDataBlob(
                        humanoidDesign,
                        HumanoidMovementDesignDemoDefaults.BakeModularStates);

                AddBlobAsset(ref characterDataBlob, out _);
                AddComponent(entity, new CharacterDataBlobReference { Blob = characterDataBlob });
            }
        }
    }
}
