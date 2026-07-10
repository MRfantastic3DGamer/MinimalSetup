using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Buffer element storing actionable metadata.
    /// Each actionable has one ActionableBufferElement and multiple ProvidedBeliefBufferElement/RequiredBeliefBufferElement entries.
    /// </summary>
    public struct ActionableBufferElement : IBufferElementData
    {
        public ActionData ActionData;
        
        // Cost data
        public float ConstCost;
        public ushort CostQueryIndex;
        public UtilityAIResultField CostField;
        public float CostFieldMultiplier;
        
        // Time data
        public float ConstTime;
        public ushort TimeQueryIndex;
        public UtilityAIResultField TimeField;
        public float TimeFieldMultiplier;
    }
}
