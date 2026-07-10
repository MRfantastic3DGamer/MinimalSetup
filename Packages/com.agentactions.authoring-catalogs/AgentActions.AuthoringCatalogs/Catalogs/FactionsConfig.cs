using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GameData.Characters
{
    [Serializable]
    public class FactionDefinition
    {
        public int Id;
        public string Name = "Faction";
        public Color EditorColor = Color.gray;
    }

    [Serializable]
    public class FactionRelationshipEntry
    {
        public int A;
        public int B;
        public FactionRelationshipType Type = FactionRelationshipType.Neutral;
    }

    [CreateAssetMenu(fileName = "FactionsConfig", menuName = "GameData/Characters/Factions Config")]
    public class FactionsConfig : ScriptableObject
    {
        public const string ResourcesAssetName = "FactionsConfig";

        [SerializeField] private List<FactionDefinition> factions = new();
        [SerializeField] private List<FactionRelationshipEntry> relationships = new();

        /// <summary>Bump in editor when relationships or faction list changes so runtime can re-bake.</summary>
        [SerializeField] private int bakeVersion;

        public IReadOnlyList<FactionDefinition> Factions => factions;
        public IReadOnlyList<FactionRelationshipEntry> Relationships => relationships;
        public int BakeVersion => bakeVersion;

#if UNITY_EDITOR
        public void EditorNotifyChanged()
        {
            bakeVersion++;
            EditorUtility.SetDirty(this);
        }
#endif

        private static FactionsConfig _instance;

        /// <summary>Loads <c>Resources/FactionsConfig</c>. Editor creates the asset on first access if missing.</summary>
        public static FactionsConfig Instance
        {
            get
            {
                if (_instance != null)
                    return _instance;

                _instance = Resources.Load<FactionsConfig>(ResourcesAssetName);
#if UNITY_EDITOR
                if (_instance == null)
                    _instance = EditorEnsureAssetExists();
#endif
                return _instance;
            }
        }

        public static void ClearInstanceCache() => _instance = null;

#if UNITY_EDITOR
        private static FactionsConfig EditorEnsureAssetExists()
        {
            const string folder = "Assets/GameData/Characters/Resources";
            var path = $"{folder}/{ResourcesAssetName}.asset";
            if (!AssetDatabase.IsValidFolder(folder))
            {
                const string parent = "Assets/GameData/Characters";
                if (!AssetDatabase.IsValidFolder(parent))
                    AssetDatabase.CreateFolder("Assets/GameData", "Characters");
                AssetDatabase.CreateFolder(parent, "Resources");
            }

            var asset = AssetDatabase.LoadAssetAtPath<FactionsConfig>(path);
            if (asset == null)
            {
                asset = CreateInstance<FactionsConfig>();
                asset.SeedDefaultFactionsIfEmpty();
                AssetDatabase.CreateAsset(asset, path);
                AssetDatabase.SaveAssetIfDirty(asset);
            }

            return asset;
        }
#endif

        private void OnEnable()
        {
            RebuildRelationshipLookup();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            foreach (var f in factions)
            {
                if (string.IsNullOrWhiteSpace(f.Name))
                    f.Name = $"Faction_{f.Id}";
            }

            RebuildRelationshipLookup();
        }
#endif

        private readonly Dictionary<long, FactionRelationshipType> _pairLookup = new();

        private static long PairKey(int x, int y)
        {
            if (x > y)
                (x, y) = (y, x);
            return ((long)x << 32) | (uint)y;
        }

        private void RebuildRelationshipLookup()
        {
            _pairLookup.Clear();
            foreach (var e in relationships)
            {
                var a = e.A;
                var b = e.B;
                if (a == b)
                    continue;
                if (a > b)
                    (a, b) = (b, a);
                _pairLookup[PairKey(a, b)] = e.Type;
            }
        }

        public void SeedDefaultFactionsIfEmpty()
        {
            if (factions.Count > 0)
                return;

            factions.Add(new FactionDefinition { Id = 0, Name = "NONE", EditorColor = new Color(0.5f, 0.5f, 0.5f) });
            factions.Add(new FactionDefinition { Id = 1, Name = "Goblin", EditorColor = new Color(0.2f, 0.7f, 0.2f) });
            relationships.Clear();
            RebuildRelationshipLookup();
        }

        public string GetName(int id)
        {
            foreach (var f in factions)
            {
                if (f.Id == id)
                    return f.Name;
            }

            return id == 0 ? "NONE" : $"Faction_{id}";
        }

        public bool TryGetId(string name, out int id)
        {
            id = 0;
            if (string.IsNullOrWhiteSpace(name))
                return false;

            foreach (var f in factions)
            {
                if (string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    id = f.Id;
                    return true;
                }
            }

            return false;
        }

#if UNITY_EDITOR
        /// <summary>Used by animation tooling: ensures a faction row exists for the given display name.</summary>
        public int GetOrCreateId(string name)
        {
            if (TryGetId(name, out var existing))
                return existing;

            var maxId = 0;
            foreach (var f in factions)
            {
                if (f.Id > maxId)
                    maxId = f.Id;
            }

            var id = maxId + 1;
            factions.Add(new FactionDefinition { Id = id, Name = name, EditorColor = Color.HSVToRGB((id * 0.17f) % 1f, 0.5f, 0.85f) });
            EditorUtility.SetDirty(this);
            RebuildRelationshipLookup();
            return id;
        }
#endif

        public FactionRelationshipType GetRelationship(int a, int b)
        {
            if (a == b)
                return FactionRelationshipType.Friend;

            return _pairLookup.TryGetValue(PairKey(a, b), out var t) ? t : FactionRelationshipType.Neutral;
        }

        /// <summary>Build popup options: display string -> id. Includes (None)=0 when <paramref name="allowNone"/>.</summary>
        public void GetFactionPopupOptions(bool allowNone, List<(string label, int id)> outPairs)
        {
            outPairs.Clear();
            if (allowNone)
                outPairs.Add(("(None)", 0));

            foreach (var f in factions)
                outPairs.Add(($"{f.Name} [{f.Id}]", f.Id));
        }
    }
}
