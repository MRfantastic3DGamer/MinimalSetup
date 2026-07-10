using Unity.AI.Navigation;
using Unity.Mathematics;
using UnityEngine;

namespace Doors
{
    public static class DoorNavLinkUtility
    {
        public const string NavLinkChildName = "door_nav_link";

        public static bool TryGetNavMeshLink(Transform doorRoot, out NavMeshLink navLink)
        {
            navLink = null;
            if (doorRoot == null)
            {
                return false;
            }

            var child = doorRoot.Find(NavLinkChildName);
            if (child != null && child.TryGetComponent(out navLink))
            {
                return true;
            }

            if (doorRoot.TryGetComponent(out navLink))
            {
                return true;
            }

            navLink = doorRoot.GetComponentInChildren<NavMeshLink>(true);
            return navLink != null;
        }

        public static float3 GetLinkCenterWorld(Transform doorRoot)
        {
            if (!TryGetNavMeshLink(doorRoot, out var navLink))
            {
                return doorRoot.position;
            }

            var linkTransform = navLink.transform;
            var start = (float3)linkTransform.TransformPoint(navLink.startPoint);
            var end = (float3)linkTransform.TransformPoint(navLink.endPoint);
            return (start + end) * 0.5f;
        }
    }
}
