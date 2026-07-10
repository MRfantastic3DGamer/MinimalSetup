namespace AI.AIRuntimeDataModels
{
    public enum StatsType : byte
    {
        Survival,
        Environmental,
        Psychological,
        /// <summary>Reads this entity's <see cref="AI.Sensor.Components.NotificationStatus"/> (own broadcast).</summary>
        Notification,
        /// <summary>Reads this entity's currently owned workpost via <see cref="AI.Workpost.WorkpostHolder"/>.</summary>
        AcquiredWorkpost,
        /// <summary>Reads this entity's <see cref="CurrentActuatorState"/> with pooled result fields.</summary>
        ActuatorState,
        /// <summary>Reads this entity's modular movement state with pooled result fields.</summary>
        MovementState,
    }
}