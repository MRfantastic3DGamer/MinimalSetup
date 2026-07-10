using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace AI.AIRuntimeDataModels
{
    public static class DataLayoutUtils
    {
        // Write ANY struct into a float4x4
        public static float4x4 Pack<T>(T data) where T : unmanaged
        {
            // Safety Check: Ensure we don't overflow the 64 bytes of a float4x4
            if (UnsafeUtility.SizeOf<T>() > 64) 
                throw new System.InvalidOperationException($"Struct {typeof(T).Name} is too large ({UnsafeUtility.SizeOf<T>()} bytes). Max 64 bytes.");

            float4x4 packed = default;
            unsafe
            {
                // Copy bytes directly from 'data' to 'packed'
                UnsafeUtility.MemCpy(&packed, &data, UnsafeUtility.SizeOf<T>());
            }
            return packed;
        }

        // Read a float4x4 back into ANY struct
        public static T Unpack<T>(float4x4 packed) where T : unmanaged
        {
            T data = default;
            unsafe
            {
                UnsafeUtility.MemCpy(&data, &packed, UnsafeUtility.SizeOf<T>());
            }
            return data;
        }
    }
}