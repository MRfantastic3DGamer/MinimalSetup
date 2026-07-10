namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Sentinel values for <see cref="IActuatorConfig.VariableStateIndex"/>.
    /// </summary>
    public static class ActuatorVariableStateIndices
    {
        /// <summary>
        /// Variable state lives in <see cref="CurrentActuatorState.PackedVariables"/> and is cleared on action exit.
        /// </summary>
        public const int Volatile = -1;
    }

    /// <summary>
    /// Per-actuator immutable configuration contract.
    /// <see cref="VariableStateIndex"/> selects where runtime variables are stored:
    /// <c>-1</c> uses volatile storage; <c>&gt;= 0</c> indexes <see cref="ActuatorVariableStateBufferElement"/>.
    /// </summary>
    public interface IActuatorConfig
    {
        /// <summary>
        /// Locator for persisted variable state. <see cref="ActuatorVariableStateIndices.Volatile"/> keeps state in
        /// <see cref="CurrentActuatorState.PackedVariables"/>; non-negative values index the persistent buffer.
        /// </summary>
        static int VariableStateIndex { get; }
    }
}
