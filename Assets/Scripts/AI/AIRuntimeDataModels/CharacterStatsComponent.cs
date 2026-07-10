using System;
using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    [Serializable]
    public struct CharacterStats : IComponentData
    {
        public float Satiety;
        public float Hydration;
        public float Energy;
        public float Vitality;

        public float MaxSatiety;

        public static CharacterStats Default => new()
        {
            Satiety = 1f,
            Hydration = 1f,
            Energy = 1f,
            Vitality = 100f,
            MaxSatiety = 100f,
        };
    }
}
