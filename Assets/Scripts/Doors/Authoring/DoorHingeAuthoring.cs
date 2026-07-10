using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Doors.Authoring
{
    [AddComponentMenu("Game/Door Hinge Authoring")]
    [DisallowMultipleComponent]
    public class DoorHingeAuthoring : MonoBehaviour
    {
        [SerializeField] private DoorAuthoring door;

        public Vector3 OpenAxisLocal = Vector3.up;
        public float OpenAngleDegrees = 90f;
        public bool UseExplicitRotations;
        public Quaternion ClosedRotation = Quaternion.identity;
        public Quaternion OpenRotation = Quaternion.identity;

        public DoorAuthoring Door => door != null ? door : door = GetComponentInParent<DoorAuthoring>();

        public Quaternion GetLocalClosedRotation()
        {
            return UseExplicitRotations ? ClosedRotation : transform.localRotation;
        }

        public Quaternion GetLocalOpenRotation()
        {
            if (UseExplicitRotations)
            {
                return OpenRotation;
            }

            var closed = transform.localRotation;
            return closed * Quaternion.AngleAxis(OpenAngleDegrees, OpenAxisLocal.normalized);
        }

        public DoorHinge GetDoorHinge(Entity doorEntity)
        {
            quaternion closedRot;
            quaternion openRot;
            
            if (UseExplicitRotations)
            {
                quaternion y90Rotation = math.mul(quaternion.AxisAngle(new float3(1, 0, 0), math.radians(90f)), transform.rotation);
                closedRot = transform.rotation;
                openRot = math.mul(OpenRotation, y90Rotation);
            }
            else
            {
                closedRot = transform.localRotation;
                openRot = math.mul(
                    closedRot,
                    quaternion.AxisAngle(
                        math.normalize(OpenAxisLocal),
                        math.radians(OpenAngleDegrees)));
            }
            return new DoorHinge
            {
                Door = doorEntity,
                ClosedRot = closedRot,
                OpenRot = openRot,
            };
        }
        
        private class Baker : Baker<DoorHingeAuthoring>
        {
            public override void Bake(DoorHingeAuthoring authoring)
            {
                var doorAuthoring = authoring.Door;
                if (doorAuthoring == null)
                {
                    return;
                }

                DependsOn(doorAuthoring);
                DependsOn(authoring.transform);

                var hingeEntity = GetEntity(authoring, TransformUsageFlags.Dynamic);
                var doorEntity = GetEntity(doorAuthoring, TransformUsageFlags.Dynamic);

                AddComponent(hingeEntity, authoring.GetDoorHinge(doorEntity));
                AddComponent(hingeEntity, new DoorHingeColliderState());
            }
        }
    }
}
