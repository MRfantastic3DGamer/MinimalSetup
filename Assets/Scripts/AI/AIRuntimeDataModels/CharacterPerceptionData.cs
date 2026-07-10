using AI.AIRuntimeDataModels;
using GameData.Characters;
using GameData.SocialZones;

namespace Character
{
    [System.Serializable]
    public struct CharacterPerceptionData
    {
        [FactionId]
        public int Faction;
        /// <summary>Diet/size and other perception flags used with <see cref="SensedAgentQueryData.FactionMask"/>.</summary>
        public CharacterFactionTag Tags;
        public float PerceivedPower;
        /// <summary>Social zones this character is allowed to occupy (bitmask from <see cref="SocialZonesConfig"/>).</summary>
        [SocialZoneMask]
        public uint AllowedZones;
        // public PerceptionTags PerceptionTags;
    }

    public struct PerceptionTags
    {
        public bool Herbivore;
        public bool Carnivore;
        public bool Omnivore;

        public int CurrentAuthorityType;
        public int CurrentRegionAuthorityType;
    }
}