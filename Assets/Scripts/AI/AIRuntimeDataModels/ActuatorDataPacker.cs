using System;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Utility class for packing/unpacking actuator data.
    /// Similar to DataLayoutUtils but specific to actuators.
    /// </summary>
    public static class ActuatorDataPacker
    {
        /// <summary>
        /// Maximum size for packed data (float4x4 = 64 bytes).
        /// </summary>
        public const int MaxPackedSize = 64;

        /// <summary>
        /// Packs a config or variables struct into a float4x4.
        /// </summary>
        public static float4x4 Pack<T>(T data) where T : unmanaged
        {
            int size = UnsafeUtility.SizeOf<T>();
            if (size > MaxPackedSize)
            {
                throw new InvalidOperationException(
                    $"Struct {typeof(T).Name} is too large ({size} bytes). Max {MaxPackedSize} bytes.");
            }

            float4x4 packed = default;
            unsafe
            {
                UnsafeUtility.MemCpy(&packed, &data, size);
            }
            return packed;
        }

        /// <summary>
        /// Unpacks a float4x4 back into a config or variables struct.
        /// </summary>
        public static T Unpack<T>(float4x4 packed) where T : unmanaged
        {
            T data = default;
            unsafe
            {
                UnsafeUtility.MemCpy(&data, &packed, UnsafeUtility.SizeOf<T>());
            }
            return data;
        }
        
        /// <summary>
        /// Unpacks with explicit ref out parameter (useful in jobs).
        /// </summary>
        public static void Unpack<T>(float4x4 packed, out T data) where T : unmanaged
        {
            data = default;
            unsafe
            {
                fixed (T* ptr = &data)
                {
                    UnsafeUtility.MemCpy(ptr, &packed, UnsafeUtility.SizeOf<T>());
                }
            }
        }
    }
}
