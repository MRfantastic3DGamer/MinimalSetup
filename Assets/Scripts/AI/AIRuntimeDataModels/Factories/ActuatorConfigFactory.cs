using AI.GOAP.Actions.Actuator.Block;
using AI.GOAP.Actions.Actuator.Equipment;
using AI.GOAP.Actions.Actuator.Flee;
using AI.GOAP.Actions.Actuator.FollowSchedule;
using AI.GOAP.Actions.Actuator.Interact;
using AI.GOAP.Actions.Actuator.Mechanism;
using AI.GOAP.Actions.Actuator.NavigateToPosition;
using AI.GOAP.Actions.Actuator.PlayAnimation;
using AI.GOAP.Actions.Actuator.ReserveSlot;
using AI.GOAP.Actions.Actuator.SendNotification;
using AI.GOAP.Actions.Actuator.Wait;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels.Factories
{
    public static class ActuatorConfigFactory
    {
        public static float4x4 Pack(
            ActuatorType actuatorType,
            NavigateToPositionConfig navigateConfig,
            WaitConfig waitConfig,
            EatConfig eatConfig,
            ReserveSlotConfig reserveSlotConfig,
            PlayAnimationConfig playAnimationConfig,
            BlockConfig blockConfig,
            FleeConfig fleeConfig,
            FollowScheduleComponents followScheduleComponents,
            UnequipToInventoryConfig unequipToInventoryConfig,
            SwitchEquipmentConfig switchEquipmentConfig,
            SendNotificationConfig sendNotificationConfig = default,
            EquipFromInventoryConfig equipFromInventoryConfig = default,
            TriggerMechanismSwitchConfig triggerMechanismSwitchConfig = default
            )
        {
            return actuatorType switch
            {
                ActuatorType.NavigateToPosition => ActuatorDataPacker.Pack(navigateConfig),
                ActuatorType.Wait => ActuatorDataPacker.Pack(waitConfig),
                ActuatorType.Eat => ActuatorDataPacker.Pack(eatConfig),
                ActuatorType.ReserveSlot => ActuatorDataPacker.Pack(reserveSlotConfig),
                ActuatorType.PlayAnimation => ActuatorDataPacker.Pack(playAnimationConfig),
                ActuatorType.Block => ActuatorDataPacker.Pack(blockConfig),
                ActuatorType.Flee => ActuatorDataPacker.Pack(fleeConfig),
                ActuatorType.FollowSchedule => ActuatorDataPacker.Pack(followScheduleComponents),
                ActuatorType.SendNotification => ActuatorDataPacker.Pack(sendNotificationConfig),
                ActuatorType.EquipFromInventory => ActuatorDataPacker.Pack(equipFromInventoryConfig),
                ActuatorType.UnequipToInventory => ActuatorDataPacker.Pack(unequipToInventoryConfig),
                ActuatorType.SwitchEquipment => ActuatorDataPacker.Pack(switchEquipmentConfig),
                ActuatorType.TriggerMechanismSwitch => ActuatorDataPacker.Pack(triggerMechanismSwitchConfig),
                _ => default
            };
        }
    }
}
