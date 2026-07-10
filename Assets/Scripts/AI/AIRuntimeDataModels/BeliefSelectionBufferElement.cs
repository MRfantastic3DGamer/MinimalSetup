using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Buffer element storing a single consideration within a BeliefSelection
    /// Multiple elements with the same Belief form a complete BeliefSelection
    /// </summary>
    public struct BeliefSelectionBufferElement : IBufferElementData
    {
        public Belief Belief;
        // Considerable data
        public float DefaultValue;
        public ushort QueryIndex;
        public UtilityAIResultField Field;
        public UtilityAIValue MinValue;
        public UtilityAIValue MaxValue;
        // Function data
        public ConsiderationFunctionData Function;
    }
}
