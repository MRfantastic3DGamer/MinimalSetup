using System;
using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Per-slot runtime query result. Query definitions live in
    /// <see cref="Character.CharacterDataBlob.QueryDefinitions"/> at the same index.
    /// </summary>
    public struct QueryResultBufferElement : IBufferElementData, IEquatable<QueryResultBufferElement>
    {
        public UtilityAIQueryResult Result;

        public bool Equals(QueryResultBufferElement other)
        {
            return Result.Equals(other.Result);
        }

        public override bool Equals(object obj)
        {
            return obj is QueryResultBufferElement other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Result.GetHashCode();
        }
    }
}
