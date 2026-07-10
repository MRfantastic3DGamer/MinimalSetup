using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>Marks an entity baked from <see cref="CharacterData.IsBeast"/>.</summary>
    public struct BeastCharacterTag : IComponentData
    {
    }

    /// <summary>
    /// Baked manipulation catalog for a beast. Options are shown on the selection wheel while beast sense is held.
    /// </summary>
    public struct BeastManipulationOptionElement : IBufferElementData
    {
        public BeastVariableStat Stat;
        public BeastStatModifyMode Mode;
        public float Value;
        /// <summary>Stable hash of the authoring label for UI display.</summary>
        public int LabelHash;
    }

    /// <summary>
    /// Pending stat changes queued on a beast (e.g. from prior sense sessions). Cleared when applied.
    /// </summary>
    public struct PendingBeastStatModificationElement : IBufferElementData
    {
        public BeastVariableStat Stat;
        public BeastStatModifyMode Mode;
        public float Value;
    }

    [System.Serializable]
    public struct CharacterVariableStatsAuthoring
    {
        public float Aggression;
        public float Drowsiness;
        public float Curiosity;
        public float Stress;
        public float SocialBattery;
        public float Comfort;
        public float Craving;

        public CharacterVariableStats ToComponent() => new()
        {
            Aggression = Aggression,
            Drowsiness = Drowsiness,
            Curiosity = Curiosity,
            Stress = Stress,
            SocialBattery = SocialBattery,
            Comfort = Comfort,
            Craving = Craving,
        };
    }

    [System.Serializable]
    public class BeastManipulationOptionDefinition
    {
        public string Label = "Adjust stat";
        public BeastVariableStat Stat = BeastVariableStat.Aggression;
        public BeastStatModifyMode Mode = BeastStatModifyMode.Add;
        public float Value = 0.1f;
    }
}
