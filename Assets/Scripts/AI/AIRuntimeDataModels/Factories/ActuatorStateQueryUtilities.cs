using AI.AIRuntimeDataModels;
using AI.GOAP.Actions.Actuator.Block;
using AI.GOAP.Actions.Actuator.FollowSchedule;
using AI.GOAP.Actions.Actuator.Interact;
using AI.GOAP.Actions.Actuator.NavigateToPosition;
using AI.GOAP.Actions.Actuator.PlayAnimation;
using AI.GOAP.Actions.Actuator.SendNotification;
using AI.GOAP.Actions.Actuator.Wait;
using AI.AIRuntimeDataModels.Factories;
using Character;
using Unity.Mathematics;

namespace AI.GOAP.Actions.Actuator
{
    /// <summary>
    /// Normalizes <see cref="CurrentActuatorState"/> into pooled <see cref="ActuatorStateResultData"/> fields.
    /// </summary>
    public static class ActuatorStateQueryUtilities
    {
        public static ActuatorStateResultData Pack(
            in CurrentActuatorState state,
            ref CharacterDataBlob blob)
        {
            var actuatorTime = 0f;
            var configuredDuration = 0f;
            var isComplete = false;

            var hasConfig = TryGetPackedConfig(ref blob, in state, out var packedConfig);
            ExtractPooledFields(
                state.CurrentActuatorType,
                state.PackedVariables,
                state.TimeInAction,
                packedConfig,
                hasConfig,
                out actuatorTime,
                out configuredDuration,
                out isComplete);

            return new ActuatorStateResultData
            {
                IsValid = 1,
                ActuatorType = (byte)state.CurrentActuatorType,
                HasActiveAction = state.HasActiveAction ? (byte)1 : (byte)0,
                IsComplete = isComplete ? (byte)1 : (byte)0,
                PreventInterruption = state.PreventInterruption ? (byte)1 : (byte)0,
                TimeInAction = state.TimeInAction,
                ActuatorInstanceId = state.CurrentActuatorInstanceId,
                ActionVariant = state.CurrentAction.Variant,
            }.WithVariablesSnapshot(state.PackedVariables);
        }

        public static ActuatorStateResultData PackFromState(in CurrentActuatorState state)
        {
            ExtractPooledFields(
                state.CurrentActuatorType,
                state.PackedVariables,
                state.TimeInAction,
                default,
                false,
                out _,
                out _,
                out var isComplete);

            return new ActuatorStateResultData
            {
                IsValid = 1,
                ActuatorType = (byte)state.CurrentActuatorType,
                HasActiveAction = state.HasActiveAction ? (byte)1 : (byte)0,
                IsComplete = isComplete ? (byte)1 : (byte)0,
                PreventInterruption = state.PreventInterruption ? (byte)1 : (byte)0,
                TimeInAction = state.TimeInAction,
                ActuatorInstanceId = state.CurrentActuatorInstanceId,
                ActionVariant = state.CurrentAction.Variant,
            }.WithVariablesSnapshot(state.PackedVariables);
        }

        public static bool TryGetPackedConfig(
            ref CharacterDataBlob blob,
            in CurrentActuatorState state,
            out float4x4 packedConfig)
        {
            packedConfig = default;
            if (!state.HasActiveAction || state.CurrentActuatorType == ActuatorType.None)
            {
                return false;
            }

            ref var maps = ref blob.ActuatorMappings;
            for (var i = 0; i < maps.Length; i++)
            {
                if (!maps[i].Matches(state.CurrentAction))
                {
                    continue;
                }

                if (maps[i].ActuatorType != state.CurrentActuatorType)
                {
                    continue;
                }

                packedConfig = maps[i].PackedConfig;
                return true;
            }

            return false;
        }

        public static void ExtractPooledFields(
            ActuatorType actuatorType,
            float4x4 packedVariables,
            float timeInAction,
            float4x4 packedConfig,
            bool hasConfig,
            out float actuatorTime,
            out float configuredDuration,
            out bool isComplete)
        {
            actuatorTime = 0f;
            configuredDuration = 0f;
            isComplete = false;

            switch (actuatorType)
            {
                case ActuatorType.Wait:
                {
                    var variables = ActuatorDataPacker.Unpack<WaitVariables>(packedVariables);
                    actuatorTime = variables.TimeWaited;
                    isComplete = variables.IsComplete;
                    if (hasConfig)
                    {
                        var config = ActuatorDataPacker.Unpack<WaitConfig>(packedConfig);
                        configuredDuration = config.Duration;
                    }
                    return;
                }
                case ActuatorType.PlayAnimation:
                {
                    var variables = ActuatorDataPacker.Unpack<PlayAnimationVariables>(packedVariables);
                    actuatorTime = variables.ElapsedTime;
                    if (hasConfig)
                    {
                        var config = ActuatorDataPacker.Unpack<PlayAnimationConfig>(packedConfig);
                        configuredDuration = config.Duration;
                        isComplete = config.CompleteOnDuration && config.Duration > 0f
                            && variables.ElapsedTime >= config.Duration;
                    }
                    return;
                }
                case ActuatorType.Block:
                {
                    var variables = ActuatorDataPacker.Unpack<BlockVariables>(packedVariables);
                    actuatorTime = variables.TimeElapsed;
                    isComplete = variables.IsComplete;
                    if (hasConfig)
                    {
                        var config = ActuatorDataPacker.Unpack<BlockConfig>(packedConfig);
                        configuredDuration = config.Duration;
                    }
                    return;
                }
                case ActuatorType.SendNotification:
                {
                    var variables = ActuatorDataPacker.Unpack<SendNotificationVariables>(packedVariables);
                    actuatorTime = variables.TimeWaited;
                    isComplete = variables.IsComplete;
                    if (hasConfig)
                    {
                        var config = ActuatorDataPacker.Unpack<SendNotificationConfig>(packedConfig);
                        configuredDuration = config.Duration;
                    }
                    return;
                }
                case ActuatorType.FollowSchedule:
                {
                    var variables = ActuatorDataPacker.Unpack<FollowScheduleVariables>(packedVariables);
                    actuatorTime = variables.TimeAtStep;
                    isComplete = variables.ReachedStep;
                    return;
                }
                case ActuatorType.NavigateToPosition:
                {
                    var variables = ActuatorDataPacker.Unpack<NavigateToPositionVariables>(packedVariables);
                    actuatorTime = variables.TimeSinceDestinationUpdate;
                    isComplete = variables.HasReachedDestination;
                    return;
                }
                case ActuatorType.Eat:
                {
                    var variables = ActuatorDataPacker.Unpack<EatVariables>(packedVariables);
                    actuatorTime = variables.SlotUsage.TimeSinceDestinationUpdate;
                    isComplete = variables.SlotUsage.HasReachedApproach;
                    return;
                }
                case ActuatorType.Flee:
                {
                    actuatorTime = timeInAction;
                    return;
                }
                case ActuatorType.ReserveSlot:
                case ActuatorType.None:
                default:
                    return;
            }
        }
    }
}
