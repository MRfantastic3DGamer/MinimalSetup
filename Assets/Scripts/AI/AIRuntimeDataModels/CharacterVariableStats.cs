using Unity.Entities;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Mutable behavioral stats used for beast manipulation, puzzles, and natural character behavior.
    /// Baked from <see cref="CharacterData.InitialVariableStats"/> when present.
    /// </summary>
    public struct CharacterVariableStats : IComponentData
    {
        public float Aggression;
        public float Drowsiness;
        public float Curiosity;
        public float Stress;
        public float SocialBattery;
        public float Comfort;
        public float Craving;

        public static CharacterVariableStats Default => new()
        {
            Aggression = 0.5f,
            Drowsiness = 0f,
            Curiosity = 0.5f,
            Stress = 0f,
            SocialBattery = 0.5f,
            Comfort = 0.5f,
            Craving = 0f,
        };

        public CharacterVariableStatsAuthoring ToAuthoring() => new()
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

    public enum BeastVariableStat : byte
    {
        Aggression = 0,
        Drowsiness = 1,
        Curiosity = 2,
        Stress = 3,
        SocialBattery = 4,
        Comfort = 5,
        Craving = 6,
    }

    public enum BeastStatModifyMode : byte
    {
        Add = 0,
        Set = 1,
        Multiply = 2,
    }

    public static class CharacterVariableStatsUtility
    {
        public static void ApplyModification(
            ref CharacterVariableStats stats,
            BeastVariableStat stat,
            BeastStatModifyMode mode,
            float value)
        {
            ref float field = ref GetFieldRef(ref stats, stat);
            switch (mode)
            {
                case BeastStatModifyMode.Set:
                    field = value;
                    break;
                case BeastStatModifyMode.Multiply:
                    field *= value;
                    break;
                default:
                    field += value;
                    break;
            }

            field = math.clamp(field, 0f, 1f);
        }

        public static ref float GetFieldRef(ref CharacterVariableStats stats, BeastVariableStat stat)
        {
            switch (stat)
            {
                case BeastVariableStat.Drowsiness:
                    return ref stats.Drowsiness;
                case BeastVariableStat.Curiosity:
                    return ref stats.Curiosity;
                case BeastVariableStat.Stress:
                    return ref stats.Stress;
                case BeastVariableStat.SocialBattery:
                    return ref stats.SocialBattery;
                case BeastVariableStat.Comfort:
                    return ref stats.Comfort;
                case BeastVariableStat.Craving:
                    return ref stats.Craving;
                default:
                    return ref stats.Aggression;
            }
        }
    }
}
