namespace GameData.Characters
{
    /// <summary>
    /// Relationship between two distinct faction ids (pair is unordered in storage).
    /// </summary>
    public enum FactionRelationshipType : byte
    {
        Friend = 0,
        Neutral = 1,
        Enemy = 2,
    }
}
