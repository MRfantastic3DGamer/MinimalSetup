using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Buffer element storing a provided belief for an actionable.
    /// Multiple elements with the same actionable index form the list of provided beliefs.
    /// </summary>
    public struct ProvidedBeliefBufferElement : IBufferElementData
    {
        public readonly int ActionableIndex; // Index into ActionableBufferElement buffer
        public readonly Belief Belief;

        public ProvidedBeliefBufferElement(int actionableIndex, Belief belief)
        {
            ActionableIndex = actionableIndex;
            Belief = belief;
        }
    }
}
