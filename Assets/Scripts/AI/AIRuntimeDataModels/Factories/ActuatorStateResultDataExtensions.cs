using AI.GOAP.Actions.Actuator;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels.Factories
{
    public static class ActuatorStateResultDataExtensions
    {
        public static unsafe void CopyVariablesSnapshotFrom(
            ref this ActuatorStateResultData data,
            float4x4 packedVariables)
        {
            fixed (byte* dest = data.VariablesSnapshot)
            {
                UnsafeUtility.MemCpy(dest, &packedVariables, ActuatorStateResultData.VariablesSnapshotBytes);
            }
        }

        public static unsafe float4x4 GetVariablesAsPacked(in this ActuatorStateResultData data)
        {
            float4x4 packed = default;
            fixed (byte* src = data.VariablesSnapshot)
            {
                UnsafeUtility.MemCpy(&packed, src, ActuatorStateResultData.VariablesSnapshotBytes);
            }

            return packed;
        }

        public static float GetDerivedActuatorTime(in this ActuatorStateResultData data)
        {
            ActuatorStateQueryUtilities.ExtractPooledFields(
                data.ActuatorTypeValue,
                data.GetVariablesAsPacked(),
                data.TimeInAction,
                default,
                false,
                out var actuatorTime,
                out _,
                out _);
            return actuatorTime;
        }

        public static float GetDerivedConfiguredDuration(in this ActuatorStateResultData data)
        {
            ActuatorStateQueryUtilities.ExtractPooledFields(
                data.ActuatorTypeValue,
                data.GetVariablesAsPacked(),
                data.TimeInAction,
                default,
                false,
                out _,
                out var configuredDuration,
                out _);
            return configuredDuration;
        }

        public static ActuatorStateResultData WithVariablesSnapshot(
            this ActuatorStateResultData data,
            float4x4 packedVariables)
        {
            data.CopyVariablesSnapshotFrom(packedVariables);
            return data;
        }
    }
}
