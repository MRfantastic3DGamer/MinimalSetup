#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AI.DataModels
{
    public static class ActionCatalogPathUtility
    {
        public static string GetTreePath(string catalogRoot, Object entry)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            var entryPath = AssetDatabase.GetAssetPath(entry);
            return GetTreePathFromAssetPath(catalogRoot, entryPath);
        }

        public static string GetTreePathFromAssetPath(string catalogRoot, string entryAssetPath)
        {
            if (string.IsNullOrEmpty(entryAssetPath))
            {
                return string.Empty;
            }

            entryAssetPath = entryAssetPath.Replace('\\', '/');
            var root = (catalogRoot ?? string.Empty).Replace('\\', '/').TrimEnd('/');

            if (!string.IsNullOrEmpty(root) &&
                entryAssetPath.StartsWith(root + "/", System.StringComparison.OrdinalIgnoreCase))
            {
                entryAssetPath = entryAssetPath.Substring(root.Length + 1);
            }

            if (entryAssetPath.EndsWith(".asset", System.StringComparison.OrdinalIgnoreCase))
            {
                entryAssetPath = entryAssetPath.Substring(0, entryAssetPath.Length - 6);
            }

            return entryAssetPath;
        }

        public static string GetAssetPathForTreePath(string catalogRoot, string treePath)
        {
            var normalized = (treePath ?? string.Empty).Replace('\\', '/').Trim('/');
            var fileName = Path.GetFileName(normalized);
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = "NewAction";
                normalized = fileName;
            }

            if (!fileName.EndsWith(".asset", System.StringComparison.OrdinalIgnoreCase))
            {
                normalized += ".asset";
            }

            var root = (catalogRoot ?? string.Empty).Replace('\\', '/').TrimEnd('/');
            return string.IsNullOrEmpty(root) ? normalized : $"{root}/{normalized}";
        }

        public static string SanitizeTreePath(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return "NewAction";
            }

            var parts = raw.Replace('\\', '/').Split('/');
            for (var i = 0; i < parts.Length; i++)
            {
                var part = parts[i].Trim();
                if (string.IsNullOrEmpty(part))
                {
                    part = "NewAction";
                }

                foreach (var c in Path.GetInvalidFileNameChars())
                {
                    part = part.Replace(c, '_');
                }

                parts[i] = part;
            }

            return string.Join("/", parts);
        }
    }
}
#endif
