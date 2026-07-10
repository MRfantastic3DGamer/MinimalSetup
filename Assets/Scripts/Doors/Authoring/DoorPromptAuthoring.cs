using AI.AIRuntimeDataModels;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Doors.Authoring
{
    [AddComponentMenu("Game/Door Prompt Authoring")]
    [RequireComponent(typeof(DoorAuthoring))]
    public class DoorPromptAuthoring : MonoBehaviour
    {
        [Tooltip("World-space anchor for the interaction prompt icon. Defaults to this transform when unset.")]
        public Transform IconAnchor;

        private class Baker : Baker<DoorPromptAuthoring>
        {
            public override void Bake(DoorPromptAuthoring authoring)
            {
                var doorEntity = GetEntity(TransformUsageFlags.Dynamic);
                var anchor = authoring.IconAnchor != null ? authoring.IconAnchor : authoring.transform;
                DependsOn(anchor);

                var doorTransform = authoring.transform;
                var localPosition = doorTransform.InverseTransformPoint(anchor.position);
                var localRotation = Quaternion.Inverse(doorTransform.rotation) * anchor.rotation;
                var localPose = float4x4.TRS(localPosition, localRotation, new float3(1f));

                AddComponent(doorEntity, new DoorPrompt
                {
                    LocalPose = localPose,
                });

                var slotBuffer = AddBuffer<InteractableSlot>(doorEntity);
                slotBuffer.Add(new InteractableSlot
                {
                    CurrentInteractor = Entity.Null,
                    Type = InteractionType.Door,
                    State = InteractionState.Free,
                    Authority = TerminationAuthority.Interactor,
                    LocalPose = localPose,
                });
            }
        }
    }
}
