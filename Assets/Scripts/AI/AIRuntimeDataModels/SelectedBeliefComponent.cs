using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Component storing the currently selected belief
    /// </summary>
    public struct SelectedBeliefComponent : IComponentData
    {
        public Belief Belief;
    }
}
