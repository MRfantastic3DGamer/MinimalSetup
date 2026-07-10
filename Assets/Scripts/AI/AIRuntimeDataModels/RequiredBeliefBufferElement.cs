using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Buffer element storing a required belief for an actionable.
    /// Multiple elements with the same actionable index form the list of required beliefs.
    /// </summary>
    public struct RequiredBeliefBufferElement : IBufferElementData
    {
        public int ActionableIndex; // Index into ActionableBufferElement buffer
        public Belief Belief;
    }
}
