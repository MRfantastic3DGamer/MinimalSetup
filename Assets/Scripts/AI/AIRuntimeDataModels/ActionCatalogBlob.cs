using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Baked runtime copy of <see cref="ActionCatalogRegistry"/> entries (excluding gameplay display name).
    /// Sparse array indexed by configured <see cref="ActionCatalogEntrySO.ActionId"/>.
    /// </summary>
    public struct ActionCatalogBlob
    {
        public BlobArray<ActionCatalogRuntimeEntry> Definitions;
    }

    public struct ActionCatalogRuntimeEntry
    {
        public byte IsDefined;
        public int Animation;
        public FixedString128Bytes Category;
    }

    /// <summary>
    /// Subscene/singleton blob for fast Burst-safe action metadata in the Entities world.
    /// </summary>
    public struct ActionCatalogData : IComponentData
    {
        public BlobAssetReference<ActionCatalogBlob> Blob;
    }

    public static class ActionCatalogBlobUtility
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetDefinitionCount(in BlobAssetReference<ActionCatalogBlob> blobRef)
        {
            if (!blobRef.IsCreated)
            {
                return 0;
            }

            ref var defs = ref blobRef.Value.Definitions;
            var count = 0;
            for (var i = 0; i < defs.Length; i++)
            {
                if (defs[i].IsDefined != 0)
                {
                    count++;
                }
            }

            return count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetSlotCount(in BlobAssetReference<ActionCatalogBlob> blobRef)
        {
            return blobRef.IsCreated ? blobRef.Value.Definitions.Length : 0;
        }

        /// <summary>
        /// Returns false if <paramref name="actionId"/> is out of range, the blob is missing, or the slot is undefined.
        /// </summary>
        public static bool TryGetDefinition(
            in BlobAssetReference<ActionCatalogBlob> blobRef,
            int actionId,
            out ActionCatalogRuntimeEntry entry)
        {
            entry = default;
            if (!blobRef.IsCreated || actionId < 0 || (uint)actionId >= (uint)blobRef.Value.Definitions.Length)
            {
                return false;
            }

            entry = blobRef.Value.Definitions[actionId];
            return entry.IsDefined != 0;
        }
    }
}
