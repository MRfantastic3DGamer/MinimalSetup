using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GameData.Animation
{
    [Serializable]
    public class ArmatureDefinition
    {
        public int Id;
        public string Name = "Armature";
    }

    [CreateAssetMenu(fileName = "ArmatureTypesConfig", menuName = "GameData/Animation/Armature Types Config")]
    public class ArmatureTypesConfig : ScriptableObject
    {
        public const string ResourcesAssetName = "ArmatureTypesConfig";

        [SerializeField] private List<ArmatureDefinition> armatures = new();

        public IReadOnlyList<ArmatureDefinition> Armatures => armatures;

        private static ArmatureTypesConfig _instance;

        public static ArmatureTypesConfig Instance
        {
            get
            {
                if (_instance != null)
                    return _instance;

                _instance = Resources.Load<ArmatureTypesConfig>(ResourcesAssetName);
#if UNITY_EDITOR
                if (_instance == null)
                    _instance = EditorEnsureAssetExists();
#endif
                return _instance;
            }
        }

        public static void ClearInstanceCache() => _instance = null;

#if UNITY_EDITOR
        private static ArmatureTypesConfig EditorEnsureAssetExists()
        {
            const string folder = "Assets/GameData/Animation/Resources";
            var path = $"{folder}/{ResourcesAssetName}.asset";
            if (!AssetDatabase.IsValidFolder("Assets/GameData/Animation"))
                AssetDatabase.CreateFolder("Assets/GameData", "Animation");
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets/GameData/Animation", "Resources");

            var asset = AssetDatabase.LoadAssetAtPath<ArmatureTypesConfig>(path);
            if (asset == null)
            {
                asset = CreateInstance<ArmatureTypesConfig>();
                asset.SeedDefaultsIfEmpty();
                AssetDatabase.CreateAsset(asset, path);
                AssetDatabase.SaveAssetIfDirty(asset);
            }

            return asset;
        }
#endif

#if UNITY_EDITOR
        private void OnValidate()
        {
            foreach (var a in armatures)
            {
                if (string.IsNullOrWhiteSpace(a.Name))
                    a.Name = $"Armature_{a.Id}";
            }
        }
#endif

        public void SeedDefaultsIfEmpty()
        {
            if (armatures.Count > 0)
                return;

            armatures.Add(new ArmatureDefinition { Id = 0, Name = "NONE" });
            armatures.Add(new ArmatureDefinition { Id = 1, Name = "Humanoid" });
        }

        public string GetName(int id)
        {
            foreach (var a in armatures)
            {
                if (a.Id == id)
                    return a.Name;
            }

            return id == 0 ? "NONE" : $"Armature_{id}";
        }

        public bool TryGetId(string name, out int id)
        {
            id = 0;
            if (string.IsNullOrWhiteSpace(name))
                return false;

            foreach (var a in armatures)
            {
                if (string.Equals(a.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    id = a.Id;
                    return true;
                }
            }

            return false;
        }

#if UNITY_EDITOR
        public int GetOrCreateId(string name)
        {
            if (TryGetId(name, out var existing))
                return existing;

            var maxId = 0;
            foreach (var a in armatures)
            {
                if (a.Id > maxId)
                    maxId = a.Id;
            }

            var id = maxId + 1;
            armatures.Add(new ArmatureDefinition { Id = id, Name = name });
            EditorUtility.SetDirty(this);
            return id;
        }
#endif

        public void GetPopupOptions(bool allowNone, List<(string label, int id)> outPairs)
        {
            outPairs.Clear();
            if (allowNone)
                outPairs.Add(("(None)", 0));

            foreach (var a in armatures)
                outPairs.Add(($"{a.Name} [{a.Id}]", a.Id));
        }
    }
}
