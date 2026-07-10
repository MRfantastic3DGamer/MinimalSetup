using AI.AIRuntimeDataModels;

namespace AI.Voice
{
    public enum EventTriggerEdgeMode : byte
    {
        Enter = 0,
        Exit = 1,
        EnterAndExit = 2,
        ImpulseWhileTrue = 3,
    }

    [System.Obsolete("Use TargetQueryDefinitionIndex on EventTriggerElement instead.")]
    public enum EventTriggerTargetBinding : byte
    {
        None = 0,
        ClosestAgentEntity = 1,
    }

    /// <summary>Baked per-character event trigger definition (stored in CharacterDataBlob).</summary>
    public struct EventTriggerElement
    {
        public ushort TriggerId;
        public ushort QueryDefinitionIndex;
        public Belief Condition;
        public EventTypeId OnEnterEvent;
        public EventTypeId OnExitEvent;
        public EventTriggerEdgeMode EdgeMode;
        /// <summary>Query whose canonical entity id populates event Target. Invalid = no target.</summary>
        public ushort TargetQueryDefinitionIndex;
        public uint CategoryMask;
        public float Cooldown;
        public float HysteresisDelta;
        public bool EmitWhileRagdoll;
        public bool RecordMemory;
        public int MemoryTypeId;
    }
}
