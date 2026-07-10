using System.Text;

namespace AI.Schedule
{
    /// <summary>
    /// Case-insensitive DJB2 hash for stable path identifiers (bake-time + ECS lookup).
    /// </summary>
    public static class NameStringHasher
    {
        public const uint EmptyName = 0u;

        public static uint Compute(string pathName)
        {
            if (string.IsNullOrWhiteSpace(pathName))
            {
                return EmptyName;
            }

            // Normalise to invariant lower case for deterministic case-insensitivity.
            pathName = pathName.Trim().ToLowerInvariant();

            unchecked
            {
                uint hash = 5381u;
                for (int i = 0; i < pathName.Length; i++)
                {
                    hash = ((hash << 5) + hash) + pathName[i];
                }

                return hash == EmptyName ? 1u : hash;
            }
        }

        /// <summary>Stable hash for a workpost point path: <c>{groupName}/{pointLabel}</c>.</summary>
        public static uint ComputeForPoint(string groupName, string pointLabel)
        {
            groupName = string.IsNullOrWhiteSpace(groupName) ? "Points" : groupName.Trim();
            pointLabel = string.IsNullOrWhiteSpace(pointLabel) ? "0" : pointLabel.Trim();
            return Compute($"{groupName}/{pointLabel}");
        }

        /// <summary>
        /// For editor-time preview when <see cref="Compute"/> is inappropriate.
        /// </summary>
        public static byte[] Utf8InvariantLower(string pathName)
        {
            pathName ??= string.Empty;
            pathName = pathName.Trim().ToLowerInvariant();
            return Encoding.UTF8.GetBytes(pathName);
        }
    }
}
