using AI.AIRuntimeDataModels.Factories;
using System;
using System.Runtime.CompilerServices;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Semantic kind of a <see cref="UtilityAIResultField"/> for reader dispatch and editor grouping.
    /// Pooled kinds (<see cref="Position"/>, <see cref="Distance"/>, …) resolve via <see cref="UtilityAIQueryResult.ResultType"/>.
    /// </summary>
    public enum UtilityAIResultFieldSemantic : byte
    {
        None = 0,
        Position,
        Distance,
        Rotation,
        MatchCount,
        EntityId,
        ThreatValue,
        SurvivalSatiety,
        SurvivalHydration,
        SurvivalEnergy,
        SurvivalVitality,
        SurvivalIsCritical,
        EnvironmentalTemperature,
        EnvironmentalCleanliness,
        EnvironmentalOxygen,
        EnvironmentalToxicity,
        PsychologicalCuriosity,
        PsychologicalStress,
        PsychologicalAggression,
        PsychologicalSocialBattery,
        PsychologicalComfort,
        PsychologicalCraving,
        ItemContainerValue,
        ItemContainerHasMatch,
        ItemContainerMatchedType,
        ItemContainerMatchedBone,
        AverageAgentPerceivedPower,
        InteractionSlotType,
        InteractionSlotState,
        InteractionSlotIndex,
        InteractionState,
        RadialSweepRadius,
        RadialSweepRotation,
        RadialSweepSpeed,
        AOEThreatExplosionRadius,
        AOEThreatSpeed,
        AOEThreatExplosionTime,
        ThrustThreatSpeed,
        ThrustThreatExplosionTime,
        ThrustThreatWeaponSize,
        NotificationType,
        NotificationHelpUrgency,
        NotificationHelpRequestThreateningPosition,
        NotificationHelpRequestThreateningDistance,
        WorkpostPriority,
        WorkpostVariant,
        WorkpostPathIndex,
        WorkpostType,
        WorkpostIsValid,
        SchedulePathIndex,
        ScheduleStepCount,
        ScheduleIsValid,
        SchedulePathHash,
        ScheduleStepIndex,
        ScheduleStepRotation,
        ScheduleStepIsValid,
        SensedAgentMemoryPerception,
        SensedAgentMemoryIsVisible,
        PersonalMemoryMatches,
        MechanismIsValid,
        MechanismStableStateId,
        MechanismPhase,
        MechanismTargetStableStateId,
        MechanismIdHash,
        MechanismSlotIdHash,
        MechanismSlotTargetStableStateId,
        ActuatorStateIsValid,
        ActuatorStateType,
        ActuatorStateHasActiveAction,
        ActuatorStateTimeInAction,
        ActuatorStateActuatorTime,
        ActuatorStateConfiguredDuration,
        ActuatorStateIsComplete,
        ActuatorStatePreventInterruption,
        ActuatorStateInstanceId,
        ActuatorStateActionVariant,
        ActuatorStateWaitTime,
        ActuatorStateWaitStarted,
        MovementStateIsValid,
        MovementStateCurrentState,
        MovementStatePreviousState,
        MovementStateTimeInState,
        MovementStateJumpBufferTimer,
        MovementStateMovementInputMagnitude,
        MovementStateIsSprinting,
        MovementStateIsRunning,
        MovementStateStatePhase,
        MovementStateStateTime,
        MovementStateStateScalar,
        MovementStateVerticalVelocity,
    }

    /// <summary>
    /// Metadata, semantic mapping, and type classification for <see cref="UtilityAIResultField"/>.
    /// All serialized ints (0–99 legacy, 200+ canonical) map to a semantic for reading and UI grouping.
    /// </summary>
    public static class UtilityAIResultFieldMeta
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UtilityAIResultFieldSemantic GetSemantic(UtilityAIResultField field)
        {
            return field switch
            {
                UtilityAIResultField.Position => UtilityAIResultFieldSemantic.Position,
                UtilityAIResultField.Distance => UtilityAIResultFieldSemantic.Distance,
                UtilityAIResultField.Rotation => UtilityAIResultFieldSemantic.Rotation,
                UtilityAIResultField.MatchCount => UtilityAIResultFieldSemantic.MatchCount,
                UtilityAIResultField.ThreatValue => UtilityAIResultFieldSemantic.ThreatValue,
                UtilityAIResultField.EntityId => UtilityAIResultFieldSemantic.EntityId,

                UtilityAIResultField.SurvivalSatiety => UtilityAIResultFieldSemantic.SurvivalSatiety,
                UtilityAIResultField.SurvivalHydration => UtilityAIResultFieldSemantic.SurvivalHydration,
                UtilityAIResultField.SurvivalEnergy => UtilityAIResultFieldSemantic.SurvivalEnergy,
                UtilityAIResultField.SurvivalVitality => UtilityAIResultFieldSemantic.SurvivalVitality,
                UtilityAIResultField.SurvivalIsCritical => UtilityAIResultFieldSemantic.SurvivalIsCritical,

                UtilityAIResultField.EnvironmentalTemperature => UtilityAIResultFieldSemantic.EnvironmentalTemperature,
                UtilityAIResultField.EnvironmentalCleanliness => UtilityAIResultFieldSemantic.EnvironmentalCleanliness,
                UtilityAIResultField.EnvironmentalOxygen => UtilityAIResultFieldSemantic.EnvironmentalOxygen,
                UtilityAIResultField.EnvironmentalToxicity => UtilityAIResultFieldSemantic.EnvironmentalToxicity,

                UtilityAIResultField.PsychologicalCuriosity => UtilityAIResultFieldSemantic.PsychologicalCuriosity,
                UtilityAIResultField.PsychologicalStress => UtilityAIResultFieldSemantic.PsychologicalStress,
                UtilityAIResultField.PsychologicalAggression => UtilityAIResultFieldSemantic.PsychologicalAggression,
                UtilityAIResultField.PsychologicalSocialBattery => UtilityAIResultFieldSemantic.PsychologicalSocialBattery,
                UtilityAIResultField.PsychologicalComfort => UtilityAIResultFieldSemantic.PsychologicalComfort,
                UtilityAIResultField.PsychologicalCraving => UtilityAIResultFieldSemantic.PsychologicalCraving,

                UtilityAIResultField.ItemContainerValue or UtilityAIResultField.InventoryCount =>
                    UtilityAIResultFieldSemantic.ItemContainerValue,
                UtilityAIResultField.ItemContainerHasMatch or UtilityAIResultField.EquipmentIsEquipped
                    or UtilityAIResultField.EquipmentLeftHand or UtilityAIResultField.EquipmentRightHand =>
                    UtilityAIResultFieldSemantic.ItemContainerHasMatch,
                UtilityAIResultField.ItemContainerMatchedType => UtilityAIResultFieldSemantic.ItemContainerMatchedType,
                UtilityAIResultField.ItemContainerMatchedBone => UtilityAIResultFieldSemantic.ItemContainerMatchedBone,

                UtilityAIResultField.ClosestItemDistance or UtilityAIResultField.AverageItemDistance
                    or UtilityAIResultField.ClosestAgentDistance or UtilityAIResultField.AverageAgentDistance
                    or UtilityAIResultField.InteractionSlotDistance or UtilityAIResultField.WorkpostDistance
                    or UtilityAIResultField.SensedAgentMemoryDistance =>
                    UtilityAIResultFieldSemantic.Distance,

                UtilityAIResultField.ClosestItemPosition or UtilityAIResultField.AverageItemPosition
                    or UtilityAIResultField.ClosestAgentPosition or UtilityAIResultField.AverageAgentPosition
                    or UtilityAIResultField.InteractionSlotPosition or UtilityAIResultField.HidingPosition
                    or UtilityAIResultField.RadialSweepCenter or UtilityAIResultField.AOEThreatCenter
                    or UtilityAIResultField.ThrustThreatCenter or UtilityAIResultField.NotificationPosition
                    or UtilityAIResultField.WorkpostPosition
                    or UtilityAIResultField.SensedAgentMemoryLastViewedPosition =>
                    UtilityAIResultFieldSemantic.Position,

                UtilityAIResultField.ItemsCount or UtilityAIResultField.AgentsCount =>
                    UtilityAIResultFieldSemantic.MatchCount,

                UtilityAIResultField.AverageAgentPerceivedPower => UtilityAIResultFieldSemantic.AverageAgentPerceivedPower,

                UtilityAIResultField.InteractionSlotType => UtilityAIResultFieldSemantic.InteractionSlotType,
                UtilityAIResultField.InteractionSlotState => UtilityAIResultFieldSemantic.InteractionSlotState,
                UtilityAIResultField.InteractionSlotIndex => UtilityAIResultFieldSemantic.InteractionSlotIndex,
                UtilityAIResultField.InteractionState => UtilityAIResultFieldSemantic.InteractionState,

                UtilityAIResultField.RadialSweepRadius => UtilityAIResultFieldSemantic.RadialSweepRadius,
                UtilityAIResultField.RadialSweepRotation => UtilityAIResultFieldSemantic.Rotation,
                UtilityAIResultField.RadialSweepSpeed => UtilityAIResultFieldSemantic.RadialSweepSpeed,
                UtilityAIResultField.RadialSweepThreatValue or UtilityAIResultField.AOEThreatValue
                    or UtilityAIResultField.ThrustThreatValue =>
                    UtilityAIResultFieldSemantic.ThreatValue,

                UtilityAIResultField.AOEThreatExplosionRadius => UtilityAIResultFieldSemantic.AOEThreatExplosionRadius,
                UtilityAIResultField.AOEThreatSpeed => UtilityAIResultFieldSemantic.AOEThreatSpeed,
                UtilityAIResultField.AOEThreatExplosionTime => UtilityAIResultFieldSemantic.AOEThreatExplosionTime,
                UtilityAIResultField.ThrustThreatSpeed => UtilityAIResultFieldSemantic.ThrustThreatSpeed,
                UtilityAIResultField.ThrustThreatExplosionTime => UtilityAIResultFieldSemantic.ThrustThreatExplosionTime,
                UtilityAIResultField.ThrustThreatWeaponSize => UtilityAIResultFieldSemantic.ThrustThreatWeaponSize,

                UtilityAIResultField.NotificationType => UtilityAIResultFieldSemantic.NotificationType,
                UtilityAIResultField.NotificationHelpUrgency => UtilityAIResultFieldSemantic.NotificationHelpUrgency,
                UtilityAIResultField.NotificationHelpRequestThreateningPosition =>
                    UtilityAIResultFieldSemantic.NotificationHelpRequestThreateningPosition,
                UtilityAIResultField.NotificationHelpRequestThreateningDistance =>
                    UtilityAIResultFieldSemantic.NotificationHelpRequestThreateningDistance,

                UtilityAIResultField.WorkpostPriority => UtilityAIResultFieldSemantic.WorkpostPriority,
                UtilityAIResultField.WorkpostVariant => UtilityAIResultFieldSemantic.WorkpostVariant,
                UtilityAIResultField.WorkpostPathIndex => UtilityAIResultFieldSemantic.WorkpostPathIndex,
                UtilityAIResultField.WorkpostType => UtilityAIResultFieldSemantic.WorkpostType,
                UtilityAIResultField.WorkpostIsValid => UtilityAIResultFieldSemantic.WorkpostIsValid,

                UtilityAIResultField.SchedulePathIndex => UtilityAIResultFieldSemantic.SchedulePathIndex,
                UtilityAIResultField.ScheduleStepCount => UtilityAIResultFieldSemantic.ScheduleStepCount,
                UtilityAIResultField.ScheduleIsValid => UtilityAIResultFieldSemantic.ScheduleIsValid,
                UtilityAIResultField.SchedulePathHash => UtilityAIResultFieldSemantic.SchedulePathHash,
                UtilityAIResultField.ScheduleStepIndex => UtilityAIResultFieldSemantic.ScheduleStepIndex,
                UtilityAIResultField.ScheduleStepRotation => UtilityAIResultFieldSemantic.Rotation,
                UtilityAIResultField.ScheduleStepIsValid => UtilityAIResultFieldSemantic.ScheduleStepIsValid,

                UtilityAIResultField.SensedAgentMemoryPerception => UtilityAIResultFieldSemantic.SensedAgentMemoryPerception,
                UtilityAIResultField.SensedAgentMemoryIsVisible => UtilityAIResultFieldSemantic.SensedAgentMemoryIsVisible,
                UtilityAIResultField.PersonalMemoryMatches => UtilityAIResultFieldSemantic.PersonalMemoryMatches,

                UtilityAIResultField.MechanismIsValid => UtilityAIResultFieldSemantic.MechanismIsValid,
                UtilityAIResultField.MechanismStableStateId => UtilityAIResultFieldSemantic.MechanismStableStateId,
                UtilityAIResultField.MechanismPhase => UtilityAIResultFieldSemantic.MechanismPhase,
                UtilityAIResultField.MechanismTargetStableStateId =>
                    UtilityAIResultFieldSemantic.MechanismTargetStableStateId,
                UtilityAIResultField.MechanismIdHash => UtilityAIResultFieldSemantic.MechanismIdHash,
                UtilityAIResultField.MechanismSlotIdHash => UtilityAIResultFieldSemantic.MechanismSlotIdHash,
                UtilityAIResultField.MechanismSlotTargetStableStateId =>
                    UtilityAIResultFieldSemantic.MechanismSlotTargetStableStateId,

                UtilityAIResultField.ActuatorStateIsValid => UtilityAIResultFieldSemantic.ActuatorStateIsValid,
                UtilityAIResultField.ActuatorStateType => UtilityAIResultFieldSemantic.ActuatorStateType,
                UtilityAIResultField.ActuatorStateHasActiveAction => UtilityAIResultFieldSemantic.ActuatorStateHasActiveAction,
                UtilityAIResultField.ActuatorStateTimeInAction => UtilityAIResultFieldSemantic.ActuatorStateTimeInAction,
                UtilityAIResultField.ActuatorStateActuatorTime => UtilityAIResultFieldSemantic.ActuatorStateActuatorTime,
                UtilityAIResultField.ActuatorStateConfiguredDuration => UtilityAIResultFieldSemantic.ActuatorStateConfiguredDuration,
                UtilityAIResultField.ActuatorStateIsComplete => UtilityAIResultFieldSemantic.ActuatorStateIsComplete,
                UtilityAIResultField.ActuatorStatePreventInterruption => UtilityAIResultFieldSemantic.ActuatorStatePreventInterruption,
                UtilityAIResultField.ActuatorStateInstanceId => UtilityAIResultFieldSemantic.ActuatorStateInstanceId,
                UtilityAIResultField.ActuatorStateActionVariant => UtilityAIResultFieldSemantic.ActuatorStateActionVariant,

                UtilityAIResultField.MovementStateIsValid => UtilityAIResultFieldSemantic.MovementStateIsValid,
                UtilityAIResultField.MovementStateCurrentState => UtilityAIResultFieldSemantic.MovementStateCurrentState,
                UtilityAIResultField.MovementStatePreviousState => UtilityAIResultFieldSemantic.MovementStatePreviousState,
                UtilityAIResultField.MovementStateTimeInState => UtilityAIResultFieldSemantic.MovementStateTimeInState,
                UtilityAIResultField.MovementStateJumpBufferTimer => UtilityAIResultFieldSemantic.MovementStateJumpBufferTimer,
                UtilityAIResultField.MovementStateMovementInputMagnitude => UtilityAIResultFieldSemantic.MovementStateMovementInputMagnitude,
                UtilityAIResultField.MovementStateIsSprinting => UtilityAIResultFieldSemantic.MovementStateIsSprinting,
                UtilityAIResultField.MovementStateIsRunning => UtilityAIResultFieldSemantic.MovementStateIsRunning,
                UtilityAIResultField.MovementStateStatePhase => UtilityAIResultFieldSemantic.MovementStateStatePhase,
                UtilityAIResultField.MovementStateStateTime => UtilityAIResultFieldSemantic.MovementStateStateTime,
                UtilityAIResultField.MovementStateStateScalar => UtilityAIResultFieldSemantic.MovementStateStateScalar,
                UtilityAIResultField.MovementStateVerticalVelocity => UtilityAIResultFieldSemantic.MovementStateVerticalVelocity,

                _ => UtilityAIResultFieldSemantic.None,
            };
        }

        /// <summary>True for canonical pooled fields (200+) and non-obsolete domain fields shown in authoring dropdowns.</summary>
        public static bool IsAuthoringVisible(UtilityAIResultField field)
        {
            if (field == UtilityAIResultField.None)
                return false;

            return !IsLegacyAlias(field);
        }

        public static bool IsLegacyAlias(UtilityAIResultField field)
        {
            return field switch
            {
                _ => false,
            };
        }

        public static bool IsCanonical(UtilityAIResultField field)
        {
            return field switch
            {
                UtilityAIResultField.Position => true,
                UtilityAIResultField.Distance => true,
                UtilityAIResultField.Rotation => true,
                UtilityAIResultField.MatchCount => true,
                UtilityAIResultField.ThreatValue => true,
                UtilityAIResultField.EntityId => true,
                _ => false,
            };
        }

        /// <summary>Returns the preferred canonical field when authoring; otherwise the field itself.</summary>
        public static UtilityAIResultField NormalizeForAuthoring(UtilityAIResultField field)
        {
            return GetSemantic(field) switch
            {
                UtilityAIResultFieldSemantic.Position when field != UtilityAIResultField.Position =>
                    UtilityAIResultField.Position,
                UtilityAIResultFieldSemantic.Distance when field != UtilityAIResultField.Distance =>
                    UtilityAIResultField.Distance,
                UtilityAIResultFieldSemantic.Rotation
                    when field is UtilityAIResultField.ScheduleStepRotation
                        or UtilityAIResultField.RadialSweepRotation =>
                    UtilityAIResultField.Rotation,
                UtilityAIResultFieldSemantic.MatchCount when field != UtilityAIResultField.MatchCount =>
                    UtilityAIResultField.MatchCount,
                UtilityAIResultFieldSemantic.ThreatValue when field != UtilityAIResultField.ThreatValue =>
                    UtilityAIResultField.ThreatValue,
                UtilityAIResultFieldSemantic.EntityId when field != UtilityAIResultField.EntityId =>
                    UtilityAIResultField.EntityId,
                UtilityAIResultFieldSemantic.ItemContainerValue when field == UtilityAIResultField.InventoryCount =>
                    UtilityAIResultField.ItemContainerValue,
                UtilityAIResultFieldSemantic.ItemContainerHasMatch
                    when field is UtilityAIResultField.EquipmentIsEquipped
                        or UtilityAIResultField.EquipmentLeftHand
                        or UtilityAIResultField.EquipmentRightHand =>
                    UtilityAIResultField.ItemContainerHasMatch,
                _ => field,
            };
        }

        public static string GetDisplayName(UtilityAIResultField field)
        {
            if (ActuatorVariableFieldCatalog.TryGetDescriptor(field, out var actuatorDescriptor))
            {
                return actuatorDescriptor.DisplayName;
            }

            if (IsLegacyAlias(field))
            {
                var normalized = NormalizeForAuthoring(field);
                if (normalized != field)
                    return $"{GetDisplayName(normalized)} (legacy {field})";
            }

            return field switch
            {
                UtilityAIResultField.None => "None",
                UtilityAIResultField.Position => "Position",
                UtilityAIResultField.Distance => "Distance",
                UtilityAIResultField.Rotation => "Rotation",
                UtilityAIResultField.MatchCount => "Match Count",
                UtilityAIResultField.ThreatValue => "Threat Value",
                UtilityAIResultField.EntityId => "Entity Id",
                UtilityAIResultField.SurvivalSatiety => "Satiety",
                UtilityAIResultField.SurvivalHydration => "Hydration",
                UtilityAIResultField.SurvivalEnergy => "Energy",
                UtilityAIResultField.SurvivalVitality => "Vitality",
                UtilityAIResultField.SurvivalIsCritical => "Is Critical",
                UtilityAIResultField.EnvironmentalTemperature => "Temperature",
                UtilityAIResultField.EnvironmentalCleanliness => "Cleanliness",
                UtilityAIResultField.EnvironmentalOxygen => "Oxygen",
                UtilityAIResultField.EnvironmentalToxicity => "Toxicity",
                UtilityAIResultField.PsychologicalCuriosity => "Curiosity",
                UtilityAIResultField.PsychologicalStress => "Stress",
                UtilityAIResultField.PsychologicalAggression => "Aggression",
                UtilityAIResultField.PsychologicalSocialBattery => "Social Battery",
                UtilityAIResultField.PsychologicalComfort => "Comfort",
                UtilityAIResultField.PsychologicalCraving => "Craving",
                UtilityAIResultField.ItemContainerValue => "Value",
                UtilityAIResultField.ItemContainerHasMatch => "Has Match",
                UtilityAIResultField.ItemContainerMatchedType => "Matched Type",
                UtilityAIResultField.ItemContainerMatchedBone => "Matched Bone",
                UtilityAIResultField.AverageAgentPerceivedPower => "Perceived Power",
                UtilityAIResultField.InteractionSlotType => "Type",
                UtilityAIResultField.InteractionSlotState => "Slot State",
                UtilityAIResultField.InteractionSlotIndex => "Slot Index",
                UtilityAIResultField.InteractionState => "Interaction State",
                UtilityAIResultField.RadialSweepRadius => "Radius",
                UtilityAIResultField.RadialSweepRotation => "Rotation",
                UtilityAIResultField.RadialSweepSpeed => "Speed",
                UtilityAIResultField.AOEThreatExplosionRadius => "Explosion Radius",
                UtilityAIResultField.AOEThreatSpeed => "Speed",
                UtilityAIResultField.AOEThreatExplosionTime => "Explosion Time",
                UtilityAIResultField.ThrustThreatSpeed => "Speed",
                UtilityAIResultField.ThrustThreatExplosionTime => "Explosion Time",
                UtilityAIResultField.ThrustThreatWeaponSize => "Weapon Size",
                UtilityAIResultField.NotificationType => "Type",
                UtilityAIResultField.NotificationHelpUrgency => "Help Urgency",
                UtilityAIResultField.NotificationHelpRequestThreateningPosition => "Threatening Position",
                UtilityAIResultField.NotificationHelpRequestThreateningDistance => "Threatening Distance",
                UtilityAIResultField.WorkpostPriority => "Priority",
                UtilityAIResultField.WorkpostVariant => "Variant",
                UtilityAIResultField.WorkpostPathIndex => "Path Index",
                UtilityAIResultField.WorkpostType => "Type",
                UtilityAIResultField.WorkpostIsValid => "Is Valid",
                UtilityAIResultField.SchedulePathIndex => "Path Index",
                UtilityAIResultField.ScheduleStepCount => "Step Count",
                UtilityAIResultField.ScheduleIsValid => "Is Valid",
                UtilityAIResultField.SchedulePathHash => "Path Hash",
                UtilityAIResultField.ScheduleStepIndex => "Step Index",
                UtilityAIResultField.ScheduleStepRotation => "Rotation",
                UtilityAIResultField.ScheduleStepIsValid => "Is Valid",
                UtilityAIResultField.SensedAgentMemoryPerception => "Perception",
                UtilityAIResultField.SensedAgentMemoryIsVisible => "Is Visible",
                UtilityAIResultField.PersonalMemoryMatches => "Matches",
                UtilityAIResultField.MechanismIsValid => "Is Valid",
                UtilityAIResultField.MechanismStableStateId => "Stable State Id",
                UtilityAIResultField.MechanismPhase => "Phase",
                UtilityAIResultField.MechanismTargetStableStateId => "Target Stable State Id",
                UtilityAIResultField.MechanismIdHash => "Mechanism Id Hash",
                UtilityAIResultField.MechanismSlotIdHash => "Slot Id Hash",
                UtilityAIResultField.MechanismSlotTargetStableStateId => "Slot Target Stable State Id",
                UtilityAIResultField.ActuatorStateIsValid => "Is Valid",
                UtilityAIResultField.ActuatorStateType => "Actuator Type",
                UtilityAIResultField.ActuatorStateHasActiveAction => "Has Active Action",
                UtilityAIResultField.ActuatorStateTimeInAction => "Time In Action",
                UtilityAIResultField.ActuatorStateActuatorTime => "Actuator Time",
                UtilityAIResultField.ActuatorStateConfiguredDuration => "Configured Duration",
                UtilityAIResultField.ActuatorStateIsComplete => "Is Complete",
                UtilityAIResultField.ActuatorStatePreventInterruption => "Prevent Interruption",
                UtilityAIResultField.ActuatorStateInstanceId => "Instance Id",
                UtilityAIResultField.ActuatorStateActionVariant => "Action Variant",
                UtilityAIResultField.MovementStateIsValid => "Is Valid",
                UtilityAIResultField.MovementStateCurrentState => "Current State",
                UtilityAIResultField.MovementStatePreviousState => "Previous State",
                UtilityAIResultField.MovementStateTimeInState => "Time In State",
                UtilityAIResultField.MovementStateJumpBufferTimer => "Jump Buffer Timer",
                UtilityAIResultField.MovementStateMovementInputMagnitude => "Movement Input Magnitude",
                UtilityAIResultField.MovementStateIsSprinting => "Is Sprinting",
                UtilityAIResultField.MovementStateIsRunning => "Is Running",
                UtilityAIResultField.MovementStateStatePhase => "State Phase",
                UtilityAIResultField.MovementStateStateTime => "State Time",
                UtilityAIResultField.MovementStateStateScalar => "State Scalar",
                UtilityAIResultField.MovementStateVerticalVelocity => "Vertical Velocity",
                _ => field.ToString(),
            };
        }

        public static string GetDropdownCategory(UtilityAIResultField field)
        {
            var semantic = GetSemantic(field);
            return semantic switch
            {
                UtilityAIResultFieldSemantic.Position or UtilityAIResultFieldSemantic.Distance
                    or UtilityAIResultFieldSemantic.Rotation
                    or UtilityAIResultFieldSemantic.MatchCount or UtilityAIResultFieldSemantic.EntityId =>
                    "Spatial",

                UtilityAIResultFieldSemantic.ThreatValue or UtilityAIResultFieldSemantic.RadialSweepRadius
                    or UtilityAIResultFieldSemantic.RadialSweepRotation or UtilityAIResultFieldSemantic.RadialSweepSpeed =>
                    "Threat/Radial Sweep",

                UtilityAIResultFieldSemantic.AOEThreatExplosionRadius or UtilityAIResultFieldSemantic.AOEThreatSpeed
                    or UtilityAIResultFieldSemantic.AOEThreatExplosionTime =>
                    "Threat/AOE",

                UtilityAIResultFieldSemantic.ThrustThreatSpeed or UtilityAIResultFieldSemantic.ThrustThreatExplosionTime
                    or UtilityAIResultFieldSemantic.ThrustThreatWeaponSize =>
                    "Threat/Thrust",

                UtilityAIResultFieldSemantic.SurvivalSatiety or UtilityAIResultFieldSemantic.SurvivalHydration
                    or UtilityAIResultFieldSemantic.SurvivalEnergy or UtilityAIResultFieldSemantic.SurvivalVitality
                    or UtilityAIResultFieldSemantic.SurvivalIsCritical =>
                    "Self Stats/Survival",

                UtilityAIResultFieldSemantic.EnvironmentalTemperature or UtilityAIResultFieldSemantic.EnvironmentalCleanliness
                    or UtilityAIResultFieldSemantic.EnvironmentalOxygen or UtilityAIResultFieldSemantic.EnvironmentalToxicity =>
                    "Self Stats/Environmental",

                UtilityAIResultFieldSemantic.PsychologicalCuriosity or UtilityAIResultFieldSemantic.PsychologicalStress
                    or UtilityAIResultFieldSemantic.PsychologicalAggression
                    or UtilityAIResultFieldSemantic.PsychologicalSocialBattery
                    or UtilityAIResultFieldSemantic.PsychologicalComfort or UtilityAIResultFieldSemantic.PsychologicalCraving =>
                    "Self Stats/Psychological",

                UtilityAIResultFieldSemantic.ItemContainerValue or UtilityAIResultFieldSemantic.ItemContainerHasMatch
                    or UtilityAIResultFieldSemantic.ItemContainerMatchedType
                    or UtilityAIResultFieldSemantic.ItemContainerMatchedBone =>
                    "Item Container",

                UtilityAIResultFieldSemantic.InteractionSlotType or UtilityAIResultFieldSemantic.InteractionSlotState
                    or UtilityAIResultFieldSemantic.InteractionSlotIndex or UtilityAIResultFieldSemantic.InteractionState =>
                    "Interaction Slot",

                UtilityAIResultFieldSemantic.NotificationType or UtilityAIResultFieldSemantic.NotificationHelpUrgency
                    or UtilityAIResultFieldSemantic.NotificationHelpRequestThreateningPosition
                    or UtilityAIResultFieldSemantic.NotificationHelpRequestThreateningDistance =>
                    "Notification",

                UtilityAIResultFieldSemantic.WorkpostPriority or UtilityAIResultFieldSemantic.WorkpostVariant
                    or UtilityAIResultFieldSemantic.WorkpostPathIndex or UtilityAIResultFieldSemantic.WorkpostType
                    or UtilityAIResultFieldSemantic.WorkpostIsValid =>
                    "Workpost",

                UtilityAIResultFieldSemantic.SchedulePathIndex or UtilityAIResultFieldSemantic.ScheduleStepCount
                    or UtilityAIResultFieldSemantic.ScheduleIsValid or UtilityAIResultFieldSemantic.SchedulePathHash =>
                    "Schedule",

                UtilityAIResultFieldSemantic.ScheduleStepIndex or UtilityAIResultFieldSemantic.ScheduleStepRotation
                    or UtilityAIResultFieldSemantic.ScheduleStepIsValid =>
                    "Schedule Step",

                UtilityAIResultFieldSemantic.SensedAgentMemoryPerception
                    or UtilityAIResultFieldSemantic.SensedAgentMemoryIsVisible =>
                    "Memory/Sensed Agent",

                UtilityAIResultFieldSemantic.PersonalMemoryMatches => "Memory/Personal",

                UtilityAIResultFieldSemantic.MechanismIsValid or UtilityAIResultFieldSemantic.MechanismStableStateId
                    or UtilityAIResultFieldSemantic.MechanismPhase
                    or UtilityAIResultFieldSemantic.MechanismTargetStableStateId
                    or UtilityAIResultFieldSemantic.MechanismIdHash =>
                    "Mechanism/State",

                UtilityAIResultFieldSemantic.MechanismSlotIdHash
                    or UtilityAIResultFieldSemantic.MechanismSlotTargetStableStateId =>
                    "Mechanism/Slot",

                UtilityAIResultFieldSemantic.AverageAgentPerceivedPower => "Spatial",

                UtilityAIResultFieldSemantic.ActuatorStateIsValid or UtilityAIResultFieldSemantic.ActuatorStateType
                    or UtilityAIResultFieldSemantic.ActuatorStateHasActiveAction
                    or UtilityAIResultFieldSemantic.ActuatorStateTimeInAction
                    or UtilityAIResultFieldSemantic.ActuatorStateActuatorTime
                    or UtilityAIResultFieldSemantic.ActuatorStateConfiguredDuration
                    or UtilityAIResultFieldSemantic.ActuatorStateIsComplete
                    or UtilityAIResultFieldSemantic.ActuatorStatePreventInterruption
                    or UtilityAIResultFieldSemantic.ActuatorStateInstanceId
                    or UtilityAIResultFieldSemantic.ActuatorStateActionVariant =>
                    "Self Stats/Actuator State",

                UtilityAIResultFieldSemantic.MovementStateIsValid or UtilityAIResultFieldSemantic.MovementStateCurrentState
                    or UtilityAIResultFieldSemantic.MovementStatePreviousState
                    or UtilityAIResultFieldSemantic.MovementStateTimeInState
                    or UtilityAIResultFieldSemantic.MovementStateJumpBufferTimer
                    or UtilityAIResultFieldSemantic.MovementStateMovementInputMagnitude
                    or UtilityAIResultFieldSemantic.MovementStateIsSprinting
                    or UtilityAIResultFieldSemantic.MovementStateIsRunning
                    or UtilityAIResultFieldSemantic.MovementStateStatePhase
                    or UtilityAIResultFieldSemantic.MovementStateStateTime
                    or UtilityAIResultFieldSemantic.MovementStateStateScalar
                    or UtilityAIResultFieldSemantic.MovementStateVerticalVelocity =>
                    "Self Stats/Movement State",

                _ => "Other",
            };
        }

        public static string GetDropdownPath(UtilityAIResultField field)
        {
            if (ActuatorVariableFieldCatalog.TryGetDescriptor(field, out var actuatorDescriptor))
            {
                return actuatorDescriptor.DropdownPath;
            }

            return $"{GetDropdownCategory(field)}/{GetDisplayName(field)}";
        }

        public static bool IsVectorField(UtilityAIResultField field)
        {
            if (ActuatorVariableFieldCatalog.TryGetDescriptor(field, out var actuatorDescriptor))
            {
                return actuatorDescriptor.Kind == ActuatorVariableFieldKind.Vector3;
            }

            return GetSemantic(field) switch
            {
                UtilityAIResultFieldSemantic.Position
                    or UtilityAIResultFieldSemantic.NotificationHelpRequestThreateningPosition =>
                    true,
                _ => false,
            };
        }

        public static bool IsRangeField(UtilityAIResultField field) =>
            GetSemantic(field) == UtilityAIResultFieldSemantic.EnvironmentalTemperature;

        public static bool IsIntField(UtilityAIResultField field)
        {
            if (ActuatorVariableFieldCatalog.TryGetDescriptor(field, out var actuatorDescriptor))
            {
                return actuatorDescriptor.Kind == ActuatorVariableFieldKind.Int;
            }

            return GetSemantic(field) switch
            {
                UtilityAIResultFieldSemantic.ItemContainerValue or UtilityAIResultFieldSemantic.ItemContainerMatchedType
                    or UtilityAIResultFieldSemantic.ItemContainerMatchedBone or UtilityAIResultFieldSemantic.MatchCount
                    or UtilityAIResultFieldSemantic.InteractionSlotType or UtilityAIResultFieldSemantic.InteractionSlotState
                    or UtilityAIResultFieldSemantic.InteractionSlotIndex or UtilityAIResultFieldSemantic.InteractionState
                    or UtilityAIResultFieldSemantic.NotificationType or UtilityAIResultFieldSemantic.WorkpostVariant
                    or UtilityAIResultFieldSemantic.WorkpostPathIndex or UtilityAIResultFieldSemantic.WorkpostType
                    or UtilityAIResultFieldSemantic.SchedulePathIndex or UtilityAIResultFieldSemantic.ScheduleStepCount
                    or UtilityAIResultFieldSemantic.ScheduleStepIndex or UtilityAIResultFieldSemantic.ActuatorStateType
                    or UtilityAIResultFieldSemantic.ActuatorStateInstanceId
                    or UtilityAIResultFieldSemantic.ActuatorStateActionVariant
                    or UtilityAIResultFieldSemantic.MovementStateCurrentState
                    or UtilityAIResultFieldSemantic.MovementStatePreviousState
                    or UtilityAIResultFieldSemantic.MovementStateStatePhase
                    or UtilityAIResultFieldSemantic.MechanismStableStateId
                    or UtilityAIResultFieldSemantic.MechanismPhase
                    or UtilityAIResultFieldSemantic.MechanismTargetStableStateId
                    or UtilityAIResultFieldSemantic.MechanismIdHash
                    or UtilityAIResultFieldSemantic.MechanismSlotIdHash
                    or UtilityAIResultFieldSemantic.MechanismSlotTargetStableStateId =>
                    true,
                _ => false,
            };
        }

        public static bool IsEntityIdField(UtilityAIResultField field) =>
            GetSemantic(field) == UtilityAIResultFieldSemantic.EntityId;

        public static bool IsBoolField(UtilityAIResultField field)
        {
            if (ActuatorVariableFieldCatalog.TryGetDescriptor(field, out var actuatorDescriptor))
            {
                return actuatorDescriptor.Kind == ActuatorVariableFieldKind.Bool;
            }

            return GetSemantic(field) switch
            {
                UtilityAIResultFieldSemantic.SurvivalIsCritical or UtilityAIResultFieldSemantic.ItemContainerHasMatch
                    or UtilityAIResultFieldSemantic.WorkpostIsValid or UtilityAIResultFieldSemantic.ScheduleIsValid
                    or UtilityAIResultFieldSemantic.ScheduleStepIsValid
                    or UtilityAIResultFieldSemantic.SensedAgentMemoryIsVisible
                    or UtilityAIResultFieldSemantic.PersonalMemoryMatches or UtilityAIResultFieldSemantic.MechanismIsValid
                    or UtilityAIResultFieldSemantic.ActuatorStateIsValid
                    or UtilityAIResultFieldSemantic.ActuatorStateHasActiveAction
                    or UtilityAIResultFieldSemantic.ActuatorStateIsComplete
                    or UtilityAIResultFieldSemantic.ActuatorStatePreventInterruption
                    or UtilityAIResultFieldSemantic.MovementStateIsValid or UtilityAIResultFieldSemantic.MovementStateIsSprinting
                    or UtilityAIResultFieldSemantic.MovementStateIsRunning =>
                    true,
                _ => false,
            };
        }
    }
}
