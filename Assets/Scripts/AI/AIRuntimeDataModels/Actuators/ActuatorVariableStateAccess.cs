using AI.GOAP.Actions.Actuator.Block;
using AI.GOAP.Actions.Actuator.Equipment;
using AI.GOAP.Actions.Actuator.Flee;
using AI.GOAP.Actions.Actuator.FollowSchedule;
using AI.GOAP.Actions.Actuator.Interact;
using AI.GOAP.Actions.Actuator.NavigateToPosition;
using AI.GOAP.Actions.Actuator.PlayAnimation;
using AI.GOAP.Actions.Actuator.ReserveSlot;
using AI.GOAP.Actions.Actuator.Wait;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Routes actuator variable state between volatile <see cref="CurrentActuatorState.PackedVariables"/>
    /// and the persistent <see cref="ActuatorVariableStateBufferElement"/> buffer.
    /// </summary>
    public static class ActuatorVariableStateAccess
    {
        public static bool UsesPersistentStorage(int variableStateIndex) => variableStateIndex >= 0;

        public static int GetVariableStateIndex(ActuatorType actuatorType)
        {
            switch (actuatorType)
            {
                case ActuatorType.NavigateToPosition:
                    return NavigateToPositionConfig.VariableStateIndex;
                case ActuatorType.Wait:
                    return WaitConfig.VariableStateIndex;
                case ActuatorType.PlayAnimation:
                    return PlayAnimationConfig.VariableStateIndex;
                case ActuatorType.Block:
                    return BlockConfig.VariableStateIndex;
                case ActuatorType.Eat:
                    return EatConfig.VariableStateIndex;
                case ActuatorType.ReserveSlot:
                    return ReserveSlotConfig.VariableStateIndex;
                case ActuatorType.Flee:
                    return FleeConfig.VariableStateIndex;
                case ActuatorType.FollowSchedule:
                    return FollowScheduleComponents.VariableStateIndex;
                case ActuatorType.EquipFromInventory:
                    return EquipFromInventoryConfig.VariableStateIndex;
                case ActuatorType.UnequipToInventory:
                    return UnequipToInventoryConfig.VariableStateIndex;
                case ActuatorType.SwitchEquipment:
                    return SwitchEquipmentConfig.VariableStateIndex;
                case ActuatorType.None:
                default:
                    return ActuatorVariableStateIndices.Volatile;
            }
        }

        public static float4x4 Load(
            int variableStateIndex,
            in DynamicBuffer<ActuatorVariableStateBufferElement> buffer)
        {
            if (variableStateIndex < 0)
            {
                return default;
            }

            if ((uint)variableStateIndex >= (uint)buffer.Length)
            {
                return default;
            }

            return buffer[variableStateIndex].PackedVariables;
        }

        public static void Store(
            int variableStateIndex,
            float4x4 packedVariables,
            ref DynamicBuffer<ActuatorVariableStateBufferElement> buffer)
        {
            if (variableStateIndex < 0)
            {
                return;
            }

            int requiredLength = variableStateIndex + 1;
            if (buffer.Length < requiredLength)
            {
                buffer.Resize(requiredLength, NativeArrayOptions.ClearMemory);
            }

            buffer[variableStateIndex] = new ActuatorVariableStateBufferElement
            {
                PackedVariables = packedVariables,
            };
        }

        public static float4x4 ResolvePackedVariables(
            ActuatorType actuatorType,
            float4x4 volatilePackedVariables,
            in DynamicBuffer<ActuatorVariableStateBufferElement> buffer)
        {
            int variableStateIndex = GetVariableStateIndex(actuatorType);
            return UsesPersistentStorage(variableStateIndex)
                ? Load(variableStateIndex, in buffer)
                : volatilePackedVariables;
        }
    }
}
