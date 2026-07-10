using GameData.Characters;

namespace Character.Faction
{
    public static class FactionRelationshipsBlobUtility
    {
        public static int FindFactionIndex(ref FactionRelationshipsBlob blob, int factionId)
        {
            for (var i = 0; i < blob.SortedFactionIds.Length; i++)
            {
                if (blob.SortedFactionIds[i] == factionId)
                    return i;
            }

            return -1;
        }

        public static FactionRelationshipType GetRelationship(ref FactionRelationshipsBlob blob, int a, int b)
        {
            if (a == b)
                return FactionRelationshipType.Friend;

            var n = blob.SortedFactionIds.Length;
            if (n == 0)
                return FactionRelationshipType.Neutral;

            var ia = FindFactionIndex(ref blob, a);
            var ib = FindFactionIndex(ref blob, b);
            if (ia < 0 || ib < 0)
                return FactionRelationshipType.Neutral;

            var idx = ia * n + ib;
            return (FactionRelationshipType)blob.RelationshipMatrixRowMajor[idx];
        }
    }
}