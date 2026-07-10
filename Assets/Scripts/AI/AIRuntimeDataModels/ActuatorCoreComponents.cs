using System;
using Unity.Entities;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Identifies the type of actuator to execute.
    /// Each actuator type has corresponding Config, Variables, and Functions.
    /// </summary>
    public enum ActuatorType : byte
    {
        None = 0,
        
        // Navigation actuators
        NavigateToPosition = 1,
        
        // Combat actuators
        PlayAnimation = 14,
        Block = 15,
        
        // Utility actuators
        Wait = 30,

        /// <summary>
        /// Wait-like actuator that plays an animation, then emits a notification (e.g. propagate knowledge).
        /// </summary>
        SendNotification = 31,

        // Interaction actuators
        Eat = 101,
        ReserveSlot = 102,

        /// <summary>
        /// Flee from a threat world position (query buffer) until the agent exceeds the configured safe distance.
        /// </summary>
        Flee = 103,

        EquipFromInventory = 104,
        UnequipToInventory = 105,
        SwitchEquipment = 106,

        /// <summary>
        /// Walk baked <see cref="AI.Schedule.ScheduleBlob"/> steps using the path index from a
        /// <see cref="UtilityAIQueryType.Schedule"/> sensor query (<see cref="FollowScheduleComponents.scheduleQuery"/>).
        /// </summary>
        FollowSchedule = 112,

        /// <summary>Use a mechanism interaction slot to request a stable-state transition.</summary>
        TriggerMechanismSwitch = 113,
    }

    public static class ActuatorQueryBinding
    {
        public const ushort InvalidQueryDefinitionIndex = ushort.MaxValue;
    }

    /// <summary>
    /// Tracks the current action execution state.
    /// Similar to CurrentStateComponent in the modular character system.
    /// </summary>
    public struct CurrentActuatorState : IComponentData
    {
        /// <summary>
        /// The currently executing action data.
        /// </summary>
        public ActionData CurrentAction;
        
        /// <summary>
        /// The previously executed action data (for OnExit logic).
        /// </summary>
        public ActionData PreviousAction;
        
        /// <summary>
        /// The actuator type currently being executed.
        /// </summary>
        public ActuatorType CurrentActuatorType;

        /// <summary>
        /// Unique identifier of the currently executing actuator mapping instance.
        /// </summary>
        public int CurrentActuatorInstanceId;
        
        /// <summary>
        /// The previous actuator type.
        /// </summary>
        public ActuatorType PreviousActuatorType;

        /// <summary>
        /// Unique identifier of the previous actuator mapping instance.
        /// </summary>
        public int PreviousActuatorInstanceId;
        
        /// <summary>
        /// Time spent in the current action.
        /// </summary>
        public float TimeInAction;
        
        /// <summary>
        /// Whether there is a valid action being executed.
        /// </summary>
        public bool HasActiveAction;
        
        /// <summary>
        /// Whether the actuator prevents interruption (for uninterruptible actions).
        /// </summary>
        public bool PreventInterruption;

        public bool PreventsActionSwitch;

        /// <summary>
        /// When false the brain pipeline (sensors / beliefs / action decision) should
        /// skip this agent because the current actuator will not allow a switch anyway.
        /// Set each frame from <see cref="ActuatorTickResult.AllowsActionSwitch"/>.
        /// </summary>
        public bool AllowsActionSwitch;
        
        /// <summary>
        /// Packed runtime variables for the current actuator (up to 64 bytes).
        /// Volatile actuators (<see cref="IActuatorConfig.VariableStateIndex"/> = -1) store state here.
        /// Persistent actuators mirror active state here while executing; the authoritative copy lives in
        /// <see cref="ActuatorVariableStateBufferElement"/> at the configured index.
        /// </summary>
        public float4x4 PackedVariables;
        
        public static CurrentActuatorState Default => new()
        {
            CurrentAction = new ActionData{Variant = -1},
            PreviousAction = new ActionData{Variant = -1},
            CurrentActuatorType = ActuatorType.None,
            CurrentActuatorInstanceId = ActuatorMappingElement.InvalidInstanceId,
            PreviousActuatorType = ActuatorType.None,
            PreviousActuatorInstanceId = ActuatorMappingElement.InvalidInstanceId,
            TimeInAction = 0f,
            HasActiveAction = false,
            PreventInterruption = false,
            PreventsActionSwitch = false,
            PackedVariables = default
        };
    }

    /// <summary>
    /// Persistent packed variable state for actuators whose config uses a non-negative
    /// <see cref="IActuatorConfig.VariableStateIndex"/>.
    /// </summary>
    public struct ActuatorVariableStateBufferElement : IBufferElementData
    {
        public float4x4 PackedVariables;
    }

    /// <summary>
    /// Maps an ActionData to an ActuatorType and its packed configuration.
    /// Stored in a buffer on each character entity.
    /// </summary>
    public struct ActuatorMappingElement : IBufferElementData
    {
        public const int InvalidInstanceId = -1;

        /// <summary>
        /// Unique per-character id for this actuator mapping object instance.
        /// </summary>
        public int ActuatorInstanceId;

        // /// <summary>
        // /// The action type and variant this mapping applies to.
        // /// </summary>
        // public ActionType ActionType;
        /// <summary>
        /// Matches <see cref="ActionData.Variant"/> (action id, for example catalog index).
        /// </summary>
        public int ActionVariant;
        
        /// <summary>
        /// The actuator type to execute for this action.
        /// </summary>
        public ActuatorType ActuatorType;
        
        /// <summary>
        /// Packed configuration data for this actuator (up to 64 bytes).
        /// </summary>
        public float4x4 PackedConfig;

        /// <summary>
        /// When non-zero, pushed to the agent personal memory queue when this actuator completes.
        /// </summary>
        public int CompletionMemoryTypeId;
        
        /// <summary>
        /// Creates a mapping from action to actuator.
        /// </summary>
        public static ActuatorMappingElement Create<TConfig>(
            ActionType actionType, 
            int variant, 
            ActuatorType actuatorType, 
            int actuatorInstanceId,
            TConfig config) where TConfig : unmanaged, IActuatorConfig
        {
            return new ActuatorMappingElement
            {
                ActuatorInstanceId = actuatorInstanceId,
                ActionVariant = variant,
                ActuatorType = actuatorType,
                PackedConfig = ActuatorDataPacker.Pack(config)
            };
        }
        
        /// <summary>
        /// Checks if this mapping matches the given action data.
        /// </summary>
        public bool Matches(in ActionData actionData)
        {
            return ActionVariant == actionData.Variant;
        }
    }

    /// <summary>
    /// Result of an actuator tick operation.
    /// </summary>
    public struct ActuatorTickResult
    {
        /// <summary>
        /// Whether the actuator prevents being interrupted.
        /// </summary>
        public bool PreventInterruption;
        
        /// <summary>
        /// Whether the actuator has completed its task.
        /// </summary>
        public bool IsComplete;
        
        /// <summary>
        /// Updated packed variables (written back to CurrentActuatorState).
        /// </summary>
        public float4x4 UpdatedVariables;

        /// <summary>
        /// When true the brain pipeline (sensors / beliefs / action decision) is
        /// skipped for this agent, saving the cost of re-planning while the
        /// current actuator is in a state that cannot transition anyway.
        /// Defaults to false (brain runs normally). Actuators opt-in by returning
        /// <c>true</c> from <see cref="ActuatorTickResult.PreventsActionSwitch"/>.
        /// </summary>
        public bool PreventsActionSwitch;
    }
}
