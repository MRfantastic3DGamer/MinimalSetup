using Unity.Entities;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Component storing the default action to use when no plan is found
    /// </summary>
    public struct DefaultActionComponent : IComponentData
    {
        public ActionData DefaultAction;
    }
}
