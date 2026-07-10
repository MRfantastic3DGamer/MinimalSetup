using System;
using System.Collections.Generic;
using AI.GOAP.Actions.Actuator.Block;
using AI.GOAP.Actions.Actuator.Equipment;
using AI.GOAP.Actions.Actuator.Flee;
using AI.GOAP.Actions.Actuator.FollowSchedule;
using AI.GOAP.Actions.Actuator.Interact;
using AI.GOAP.Actions.Actuator.NavigateToPosition;
using AI.GOAP.Actions.Actuator.PlayAnimation;
using AI.GOAP.Actions.Actuator.ReserveSlot;
using AI.GOAP.Actions.Actuator.SendNotification;
using AI.GOAP.Actions.Actuator.Wait;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels.Factories
{
    public enum ActuatorVariableFieldKind : byte
    {
        Float,
        Int,
        Bool,
        Vector3,
    }

    public readonly struct ActuatorVariableFieldDescriptor
    {
        public readonly UtilityAIResultField Field;
        public readonly ActuatorType ActuatorType;
        public readonly string DisplayName;
        public readonly string DropdownPath;
        public readonly ActuatorVariableFieldKind Kind;

        public ActuatorVariableFieldDescriptor(
            UtilityAIResultField field,
            ActuatorType actuatorType,
            string displayName,
            string dropdownPath,
            ActuatorVariableFieldKind kind)
        {
            Field = field;
            ActuatorType = actuatorType;
            DisplayName = displayName;
            DropdownPath = dropdownPath;
            Kind = kind;
        }
    }

    /// <summary>
    /// Maps <see cref="UtilityAIResultField"/> actuator-variable members to runtime reads from
    /// <see cref="ActuatorStateResultData.VariablesSnapshot"/>.
    /// </summary>
    public static class ActuatorVariableFieldCatalog
    {
        private static readonly ActuatorVariableFieldDescriptor[] s_Descriptors =
        {
            new(UtilityAIResultField.ActuatorVar_Wait_TimeWaited, ActuatorType.Wait, "Time Waited", "Actuator State/Wait/Time Waited", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_Wait_IsComplete, ActuatorType.Wait, "Is Complete", "Actuator State/Wait/Is Complete", ActuatorVariableFieldKind.Bool),

            new(UtilityAIResultField.ActuatorVar_PlayAnimation_ElapsedTime, ActuatorType.PlayAnimation, "Elapsed Time", "Actuator State/Play Animation/Elapsed Time", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_PlayAnimation_HitboxWindowActive, ActuatorType.PlayAnimation, "Hitbox Window Active", "Actuator State/Play Animation/Hitbox Window Active", ActuatorVariableFieldKind.Bool),

            new(UtilityAIResultField.ActuatorVar_Block_TimeElapsed, ActuatorType.Block, "Time Elapsed", "Actuator State/Block/Time Elapsed", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_Block_IsComplete, ActuatorType.Block, "Is Complete", "Actuator State/Block/Is Complete", ActuatorVariableFieldKind.Bool),
            new(UtilityAIResultField.ActuatorVar_Block_WasNotificationSet, ActuatorType.Block, "Was Notification Set", "Actuator State/Block/Was Notification Set", ActuatorVariableFieldKind.Bool),
            new(UtilityAIResultField.ActuatorVar_Block_LastUrgency, ActuatorType.Block, "Last Urgency", "Actuator State/Block/Last Urgency", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_Block_ClearNotificationOnExit, ActuatorType.Block, "Clear Notification On Exit", "Actuator State/Block/Clear Notification On Exit", ActuatorVariableFieldKind.Bool),

            new(UtilityAIResultField.ActuatorVar_SendNotification_TimeWaited, ActuatorType.SendNotification, "Time Waited", "Actuator State/Send Notification/Time Waited", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_SendNotification_IsComplete, ActuatorType.SendNotification, "Is Complete", "Actuator State/Send Notification/Is Complete", ActuatorVariableFieldKind.Bool),
            new(UtilityAIResultField.ActuatorVar_SendNotification_NotificationSet, ActuatorType.SendNotification, "Notification Set", "Actuator State/Send Notification/Notification Set", ActuatorVariableFieldKind.Bool),

            new(UtilityAIResultField.ActuatorVar_FollowSchedule_CurrentStepIndex, ActuatorType.FollowSchedule, "Current Step Index", "Actuator State/Follow Schedule/Current Step Index", ActuatorVariableFieldKind.Int),
            new(UtilityAIResultField.ActuatorVar_FollowSchedule_TimeAtStep, ActuatorType.FollowSchedule, "Time At Step", "Actuator State/Follow Schedule/Time At Step", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_FollowSchedule_ReachedStep, ActuatorType.FollowSchedule, "Reached Step", "Actuator State/Follow Schedule/Reached Step", ActuatorVariableFieldKind.Bool),
            new(UtilityAIResultField.ActuatorVar_FollowSchedule_StepLoopPathHashCache, ActuatorType.FollowSchedule, "Step Loop Path Hash", "Actuator State/Follow Schedule/Step Loop Path Hash", ActuatorVariableFieldKind.Int),

            new(UtilityAIResultField.ActuatorVar_Navigate_CurrentDestination, ActuatorType.NavigateToPosition, "Current Destination", "Actuator State/Navigate/Current Destination", ActuatorVariableFieldKind.Vector3),
            new(UtilityAIResultField.ActuatorVar_Navigate_TimeSinceDestinationUpdate, ActuatorType.NavigateToPosition, "Time Since Destination Update", "Actuator State/Navigate/Time Since Destination Update", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_Navigate_IsNavigating, ActuatorType.NavigateToPosition, "Is Navigating", "Actuator State/Navigate/Is Navigating", ActuatorVariableFieldKind.Bool),
            new(UtilityAIResultField.ActuatorVar_Navigate_HasReachedDestination, ActuatorType.NavigateToPosition, "Has Reached Destination", "Actuator State/Navigate/Has Reached Destination", ActuatorVariableFieldKind.Bool),
            new(UtilityAIResultField.ActuatorVar_Navigate_LastDistanceToTarget, ActuatorType.NavigateToPosition, "Last Distance To Target", "Actuator State/Navigate/Last Distance To Target", ActuatorVariableFieldKind.Float),

            new(UtilityAIResultField.ActuatorVar_Eat_Phase, ActuatorType.Eat, "Phase", "Actuator State/Eat/Phase", ActuatorVariableFieldKind.Int),
            new(UtilityAIResultField.ActuatorVar_Eat_CurrentDestination, ActuatorType.Eat, "Current Destination", "Actuator State/Eat/Current Destination", ActuatorVariableFieldKind.Vector3),
            new(UtilityAIResultField.ActuatorVar_Eat_TimeSinceDestinationUpdate, ActuatorType.Eat, "Time Since Destination Update", "Actuator State/Eat/Time Since Destination Update", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_Eat_IsNavigating, ActuatorType.Eat, "Is Navigating", "Actuator State/Eat/Is Navigating", ActuatorVariableFieldKind.Bool),
            new(UtilityAIResultField.ActuatorVar_Eat_HasReachedApproach, ActuatorType.Eat, "Has Reached Approach", "Actuator State/Eat/Has Reached Approach", ActuatorVariableFieldKind.Bool),
            new(UtilityAIResultField.ActuatorVar_Eat_LastDistanceToTarget, ActuatorType.Eat, "Last Distance To Target", "Actuator State/Eat/Last Distance To Target", ActuatorVariableFieldKind.Float),

            new(UtilityAIResultField.ActuatorVar_Flee_EscapeDestination, ActuatorType.Flee, "Escape Destination", "Actuator State/Flee/Escape Destination", ActuatorVariableFieldKind.Vector3),

            new(UtilityAIResultField.ActuatorVar_ReserveSlot_ReservationRequested, ActuatorType.ReserveSlot, "Reservation Requested", "Actuator State/Reserve Slot/Reservation Requested", ActuatorVariableFieldKind.Bool),

            new(UtilityAIResultField.ActuatorVar_EquipFromInventory_ElapsedTime, ActuatorType.EquipFromInventory, "Elapsed Time", "Actuator State/Equip From Inventory/Elapsed Time", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_EquipFromInventory_SwitchApplied, ActuatorType.EquipFromInventory, "Switch Applied", "Actuator State/Equip From Inventory/Switch Applied", ActuatorVariableFieldKind.Bool),

            new(UtilityAIResultField.ActuatorVar_UnequipToInventory_ElapsedTime, ActuatorType.UnequipToInventory, "Elapsed Time", "Actuator State/Unequip To Inventory/Elapsed Time", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_UnequipToInventory_SwitchApplied, ActuatorType.UnequipToInventory, "Switch Applied", "Actuator State/Unequip To Inventory/Switch Applied", ActuatorVariableFieldKind.Bool),

            new(UtilityAIResultField.ActuatorVar_SwitchEquipment_ElapsedTime, ActuatorType.SwitchEquipment, "Elapsed Time", "Actuator State/Switch Equipment/Elapsed Time", ActuatorVariableFieldKind.Float),
            new(UtilityAIResultField.ActuatorVar_SwitchEquipment_SwitchApplied, ActuatorType.SwitchEquipment, "Switch Applied", "Actuator State/Switch Equipment/Switch Applied", ActuatorVariableFieldKind.Bool),
        };

        private static readonly Dictionary<UtilityAIResultField, ActuatorVariableFieldDescriptor> s_ByField = BuildLookup();

        public static bool IsActuatorVariableField(UtilityAIResultField field) =>
            (int)field >= (int)UtilityAIResultField.ActuatorVar_Wait_TimeWaited &&
            (int)field <= (int)UtilityAIResultField.ActuatorVar_SwitchEquipment_SwitchApplied;

        public static bool TryGetDescriptor(UtilityAIResultField field, out ActuatorVariableFieldDescriptor descriptor) =>
            s_ByField.TryGetValue(field, out descriptor);

        public static IReadOnlyList<ActuatorVariableFieldDescriptor> Descriptors => s_Descriptors;

        public static void CollectFieldsForActuatorType(ActuatorType actuatorType, List<UtilityAIResultField> fields)
        {
            for (int i = 0; i < s_Descriptors.Length; i++)
            {
                if (s_Descriptors[i].ActuatorType == actuatorType)
                {
                    fields.Add(s_Descriptors[i].Field);
                }
            }
        }

        public static bool TryRead(
            UtilityAIResultField field,
            in ActuatorStateResultData data,
            out UtilityAIValue value)
        {
            value = default;
            if (!TryGetDescriptor(field, out var descriptor) ||
                data.ActuatorTypeValue != descriptor.ActuatorType)
            {
                return false;
            }

            var packed = data.GetVariablesAsPacked();
            value = descriptor.Field switch
            {
                UtilityAIResultField.ActuatorVar_Wait_TimeWaited =>
                    ActuatorDataPacker.Unpack<WaitVariables>(packed).TimeWaited,
                UtilityAIResultField.ActuatorVar_Wait_IsComplete =>
                    ActuatorDataPacker.Unpack<WaitVariables>(packed).IsComplete,

                UtilityAIResultField.ActuatorVar_PlayAnimation_ElapsedTime =>
                    ActuatorDataPacker.Unpack<PlayAnimationVariables>(packed).ElapsedTime,
                UtilityAIResultField.ActuatorVar_PlayAnimation_HitboxWindowActive =>
                    ActuatorDataPacker.Unpack<PlayAnimationVariables>(packed).HitboxWindowActive,

                UtilityAIResultField.ActuatorVar_Block_TimeElapsed =>
                    ActuatorDataPacker.Unpack<BlockVariables>(packed).TimeElapsed,
                UtilityAIResultField.ActuatorVar_Block_IsComplete =>
                    ActuatorDataPacker.Unpack<BlockVariables>(packed).IsComplete,
                UtilityAIResultField.ActuatorVar_Block_WasNotificationSet =>
                    ActuatorDataPacker.Unpack<BlockVariables>(packed).WasNotificationSet,
                UtilityAIResultField.ActuatorVar_Block_LastUrgency =>
                    ActuatorDataPacker.Unpack<BlockVariables>(packed).LastUrgency,
                UtilityAIResultField.ActuatorVar_Block_ClearNotificationOnExit =>
                    ActuatorDataPacker.Unpack<BlockVariables>(packed).ClearNotificationOnExit,

                UtilityAIResultField.ActuatorVar_SendNotification_TimeWaited =>
                    ActuatorDataPacker.Unpack<SendNotificationVariables>(packed).TimeWaited,
                UtilityAIResultField.ActuatorVar_SendNotification_IsComplete =>
                    ActuatorDataPacker.Unpack<SendNotificationVariables>(packed).IsComplete,
                UtilityAIResultField.ActuatorVar_SendNotification_NotificationSet =>
                    ActuatorDataPacker.Unpack<SendNotificationVariables>(packed).NotificationSet,

                UtilityAIResultField.ActuatorVar_FollowSchedule_CurrentStepIndex =>
                    ActuatorDataPacker.Unpack<FollowScheduleVariables>(packed).CurrentStepIndex,
                UtilityAIResultField.ActuatorVar_FollowSchedule_TimeAtStep =>
                    ActuatorDataPacker.Unpack<FollowScheduleVariables>(packed).TimeAtStep,
                UtilityAIResultField.ActuatorVar_FollowSchedule_ReachedStep =>
                    ActuatorDataPacker.Unpack<FollowScheduleVariables>(packed).ReachedStep,
                UtilityAIResultField.ActuatorVar_FollowSchedule_StepLoopPathHashCache =>
                    (int)ActuatorDataPacker.Unpack<FollowScheduleVariables>(packed).StepLoopPathHashCache,

                UtilityAIResultField.ActuatorVar_Navigate_CurrentDestination =>
                    new UtilityAIValue((float3)ActuatorDataPacker.Unpack<NavigateToPositionVariables>(packed).CurrentDestination),
                UtilityAIResultField.ActuatorVar_Navigate_TimeSinceDestinationUpdate =>
                    ActuatorDataPacker.Unpack<NavigateToPositionVariables>(packed).TimeSinceDestinationUpdate,
                UtilityAIResultField.ActuatorVar_Navigate_IsNavigating =>
                    ActuatorDataPacker.Unpack<NavigateToPositionVariables>(packed).IsNavigating,
                UtilityAIResultField.ActuatorVar_Navigate_HasReachedDestination =>
                    ActuatorDataPacker.Unpack<NavigateToPositionVariables>(packed).HasReachedDestination,
                UtilityAIResultField.ActuatorVar_Navigate_LastDistanceToTarget =>
                    ActuatorDataPacker.Unpack<NavigateToPositionVariables>(packed).LastDistanceToTarget,

                UtilityAIResultField.ActuatorVar_Eat_Phase =>
                    (int)ActuatorDataPacker.Unpack<EatVariables>(packed).SlotUsage.Phase,
                UtilityAIResultField.ActuatorVar_Eat_CurrentDestination =>
                    new UtilityAIValue(ActuatorDataPacker.Unpack<EatVariables>(packed).SlotUsage.CurrentDestination),
                UtilityAIResultField.ActuatorVar_Eat_TimeSinceDestinationUpdate =>
                    ActuatorDataPacker.Unpack<EatVariables>(packed).SlotUsage.TimeSinceDestinationUpdate,
                UtilityAIResultField.ActuatorVar_Eat_IsNavigating =>
                    ActuatorDataPacker.Unpack<EatVariables>(packed).SlotUsage.IsNavigating,
                UtilityAIResultField.ActuatorVar_Eat_HasReachedApproach =>
                    ActuatorDataPacker.Unpack<EatVariables>(packed).SlotUsage.HasReachedApproach,
                UtilityAIResultField.ActuatorVar_Eat_LastDistanceToTarget =>
                    ActuatorDataPacker.Unpack<EatVariables>(packed).SlotUsage.LastDistanceToTarget,

                UtilityAIResultField.ActuatorVar_Flee_EscapeDestination =>
                    new UtilityAIValue(ActuatorDataPacker.Unpack<FleeVariables>(packed).EscapeDestination),

                UtilityAIResultField.ActuatorVar_ReserveSlot_ReservationRequested =>
                    ActuatorDataPacker.Unpack<ReserveSlotVariables>(packed).ReservationRequested,

                UtilityAIResultField.ActuatorVar_EquipFromInventory_ElapsedTime =>
                    ActuatorDataPacker.Unpack<EquipFromInventoryVariables>(packed).ElapsedTime,
                UtilityAIResultField.ActuatorVar_EquipFromInventory_SwitchApplied =>
                    ActuatorDataPacker.Unpack<EquipFromInventoryVariables>(packed).SwitchApplied != 0,

                UtilityAIResultField.ActuatorVar_UnequipToInventory_ElapsedTime =>
                    ActuatorDataPacker.Unpack<UnequipToInventoryVariables>(packed).ElapsedTime,
                UtilityAIResultField.ActuatorVar_UnequipToInventory_SwitchApplied =>
                    ActuatorDataPacker.Unpack<UnequipToInventoryVariables>(packed).SwitchApplied != 0,

                UtilityAIResultField.ActuatorVar_SwitchEquipment_ElapsedTime =>
                    ActuatorDataPacker.Unpack<SwitchEquipmentVariables>(packed).ElapsedTime,
                UtilityAIResultField.ActuatorVar_SwitchEquipment_SwitchApplied =>
                    ActuatorDataPacker.Unpack<SwitchEquipmentVariables>(packed).SwitchApplied != 0,

                _ => default,
            };

            return true;
        }

        public static bool TryRead(
            UtilityAIResultField field,
            in UtilityAIQueryResult result,
            out UtilityAIValue value)
        {
            value = default;
            if (result.ResultType != UtilityAIResultType.ActuatorState)
            {
                return false;
            }

            return TryRead(field, result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState), out value);
        }

        private static Dictionary<UtilityAIResultField, ActuatorVariableFieldDescriptor> BuildLookup()
        {
            var map = new Dictionary<UtilityAIResultField, ActuatorVariableFieldDescriptor>(s_Descriptors.Length);
            for (int i = 0; i < s_Descriptors.Length; i++)
            {
                map[s_Descriptors[i].Field] = s_Descriptors[i];
            }

            return map;
        }
    }
}
