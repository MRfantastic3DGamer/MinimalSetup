using Unity.Entities;

namespace Character.Faction
{
    /// <summary>
    /// Baked copy of <see cref="FactionsConfig"/> relationship matrix for Burst jobs.
    /// </summary>
    public struct FactionRelationshipsBlob
    {
        public BlobArray<int> SortedFactionIds;
        /// <summary>Row-major N×N, byte = <see cref="FactionRelationshipType"/>.</summary>
        public BlobArray<byte> RelationshipMatrixRowMajor;
    }

    public struct FactionRelationshipsBlobReference : IComponentData
    {
        public BlobAssetReference<FactionRelationshipsBlob> Blob;
    }

    public struct FactionRelationshipBakeVersion : IComponentData
    {
        public int Value;
    }

    public struct FactionRelationshipsSingletonTag : IComponentData
    {
    }
}
