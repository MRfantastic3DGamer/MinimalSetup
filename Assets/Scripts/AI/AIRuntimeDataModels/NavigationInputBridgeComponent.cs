using Unity.Entities;

namespace Character.Navigation
{
    /// <summary>
    /// Component that controls the bridge between Navigation (AgentBody) and Character Input (CharacterControl).
    /// When enabled, the navigation system's output (AgentBody.Force) will be converted to character movement input.
    /// This allows AI-controlled characters to use the same locomotion system as player-controlled characters.
    /// 
    /// Pipeline: Brain -> ActuatorExecutionSystem -> AgentBody -> NavigationMotionBridgeSystem -> CharacterControl -> Locomotion
    /// </summary>
    public struct NavigationInputBridgeComponent : IComponentData
    {
        /// <summary>
        /// When true, navigation output is converted to character input.
        /// When false, the character input is not modified by navigation.
        /// </summary>
        public bool IsEnabled;

        /// <summary>
        /// Multiplier for the navigation force when converting to character input.
        /// Use values less than 1 for slower movement, greater than 1 for faster.
        /// </summary>
        public float SpeedMultiplier;

        /// <summary>
        /// Minimum force magnitude required to trigger movement.
        /// Helps prevent jittery movement at very low speeds.
        /// </summary>
        public float MinForceThreshold;

        /// <summary>
        /// If true, the move vector will be normalized (direction only, speed controlled by locomotion).
        /// If false, the force magnitude affects the move vector.
        /// </summary>
        public bool NormalizeOutput;

        /// <summary>
        /// Returns default configuration with bridge enabled.
        /// </summary>
        public static NavigationInputBridgeComponent Default => new()
        {
            IsEnabled = true,
            SpeedMultiplier = 1f,
            MinForceThreshold = 0.01f,
            NormalizeOutput = true
        };

        /// <summary>
        /// Returns configuration with bridge disabled.
        /// </summary>
        public static NavigationInputBridgeComponent Disabled => new()
        {
            IsEnabled = false,
            SpeedMultiplier = 1f,
            MinForceThreshold = 0.01f,
            NormalizeOutput = true
        };
    }

    /// <summary>
    /// Tag component to indicate an entity uses navigation-driven character control.
    /// Entities with this tag and the required components will have their navigation
    /// output converted to character input automatically.
    /// </summary>
    public struct NavigationDrivenCharacterTag : IComponentData { }
}
