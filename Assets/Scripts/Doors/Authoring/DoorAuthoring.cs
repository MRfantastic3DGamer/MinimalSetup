using System;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Doors.Authoring
{
    [Serializable]
    public class DoorHingeDefinition
    {
        public Transform HingeTransform;
    }

    [AddComponentMenu("Game/Door Authoring")]
    public class DoorAuthoring : MonoBehaviour
    {
        [Header("Door motion")]
        [Min(0.01f)]
        public float OpenSpeed = 8f;

        [Min(0.01f)]
        public float CloseSpeed = 4f;

        [Min(0f)]
        public float AutoCloseDelay = 2f;

        [Header("Link matching")]
        [Min(0.1f)]
        public float MatchRadius = 2f;

        [Header("Debug")]
        public bool RuntimeDebugDraw;

        [Header("Import source")]
        [Tooltip("Sibling .door.json used when this prefab was built from Blender.")]
        [SerializeField]
        private TextAsset sourceDoorJson;

        public TextAsset SourceDoorJson => sourceDoorJson;

        [HideInInspector]
        public DoorHingeDefinition[] Hinges = Array.Empty<DoorHingeDefinition>();

        private class Baker : Baker<DoorAuthoring>
        {
            public override void Bake(DoorAuthoring authoring)
            {
                var doorEntity = GetEntity(TransformUsageFlags.Dynamic);
                float matchRadius = math.max(0.1f, authoring.MatchRadius);

                if (DoorNavLinkUtility.TryGetNavMeshLink(authoring.transform, out var navLink))
                {
                    DependsOn(navLink);
                }

                AddComponent(doorEntity, new Door
                {
                    OpenAmount = 0f,
                    OpenSpeed = authoring.OpenSpeed,
                    CloseSpeed = authoring.CloseSpeed,
                    AutoCloseDelay = authoring.AutoCloseDelay,
                    TimeSinceLastUse = 0f,
                    OpenRequested = false,
                    TargetOpen = false,
                });

                AddComponent(doorEntity, new DoorLink
                {
                    Center = DoorNavLinkUtility.GetLinkCenterWorld(authoring.transform),
                    MatchRadiusSq = matchRadius * matchRadius,
                });
            }
        }

        #if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (Hinges == null)
                return;

            foreach (var hinge in Hinges)
            {
                if (hinge == null || hinge.HingeTransform == null)
                    continue;

                var hingeAuthoring = hinge.HingeTransform.GetComponent<DoorHingeAuthoring>();
                if (hingeAuthoring == null)
                    continue;

                Transform t = hinge.HingeTransform;
                Vector3 center = t.position;

                Quaternion localClosed = hingeAuthoring.GetLocalClosedRotation();
                Quaternion localOpen = hingeAuthoring.GetLocalOpenRotation();

                // Convert local rotations to world space
                Quaternion parentRot = t.parent != null ? t.parent.rotation : Quaternion.identity;
                Quaternion worldClosed = parentRot * localClosed;
                Quaternion worldOpen = parentRot * localOpen;

                // Determine the axis and angle of the swing
                Vector3 localAxis;
                float angle;

                if (hingeAuthoring.UseExplicitRotations)
                {
                    // Calculate the difference between closed and open
                    Quaternion delta = Quaternion.Inverse(localClosed) * localOpen;
                    delta.ToAngleAxis(out angle, out localAxis);
                    
                    // ToAngleAxis returns 0-360. Wrap to -180 to 180 for the shortest arc path.
                    if (angle > 180f) angle -= 360f;
                }
                else
                {
                    localAxis = hingeAuthoring.OpenAxisLocal.normalized;
                    angle = hingeAuthoring.OpenAngleDegrees;
                }

                // Convert the local rotation axis to a world direction
                Vector3 worldAxis = worldClosed * localAxis;

                // Find a vector perpendicular to the rotation axis to act as our visual "door pointer"
                Vector3 localPointer = Vector3.forward;
                if (Mathf.Abs(Vector3.Dot(localAxis, localPointer)) > 0.9f)
                {
                    localPointer = Vector3.right;
                }
                localPointer = Vector3.ProjectOnPlane(localPointer, localAxis).normalized;

                // Calculate the start and end vectors for the visualization
                Vector3 worldStartDir = worldClosed * localPointer;
                Vector3 worldEndDir = worldOpen * localPointer;

                float drawRadius = 1.0f; // Visual length of the gizmo

                // 1. Draw a faint full circle showing the plane of rotation
                UnityEditor.Handles.color = new Color(1f, 1f, 1f, 0.1f);
                UnityEditor.Handles.DrawWireDisc(center, worldAxis, drawRadius);

                // 2. Draw the shaded arc showing the actual travel path
                UnityEditor.Handles.color = new Color(0f, 1f, 0f, 0.15f);
                UnityEditor.Handles.DrawSolidArc(center, worldAxis, worldStartDir, angle, drawRadius);
                
                UnityEditor.Handles.color = new Color(0f, 1f, 0f, 0.6f);
                UnityEditor.Handles.DrawWireArc(center, worldAxis, worldStartDir, angle, drawRadius);

                // 3. Draw Closed Position (Red)
                Gizmos.color = Color.red;
                Gizmos.DrawLine(center, center + worldStartDir * drawRadius);
                Gizmos.DrawSphere(center + worldStartDir * drawRadius, 0.04f);

                // 4. Draw Open Position (Cyan)
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(center, center + worldEndDir * drawRadius);
                Gizmos.DrawSphere(center + worldEndDir * drawRadius, 0.04f);

                // 5. Draw the Rotation Axis (Yellow)
                Gizmos.color = Color.yellow;
                Gizmos.DrawRay(center, worldAxis * 0.5f);
            }
        }
#endif
    }
}
