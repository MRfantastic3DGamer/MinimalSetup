using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Component storing the currently decided action from the GOAP planner
    /// </summary>
    public struct DecidedActionComponent : IComponentData
    {
        public ActionData ActionData;
        public bool HasAction; // Used to indicate if ActionData is valid
    }
}
