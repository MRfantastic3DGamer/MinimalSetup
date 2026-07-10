using Unity.Entities;

namespace AI.Memory
{
    /// <summary>Count of active entries in the character's fixed-size personal memory buffer.</summary>
    public struct AgentPersonalMemoryState : IComponentData
    {
        public byte Count;
    }

    /// <summary>
    /// One slot in the personal memory buffer. <see cref="PackedValue"/> stores the memory type id in v1;
    /// future versions may pack multiple sub-values per int.
    /// </summary>
    public struct AgentMemorySlotElement : IBufferElementData
    {
        public int PackedValue;
    }
}
