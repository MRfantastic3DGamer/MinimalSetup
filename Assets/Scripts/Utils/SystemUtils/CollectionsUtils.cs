using Unity.Collections;

namespace MathUtils
{
    public static class CollectionsUtils
    {
        /// <summary>
        /// Insertion sort on parallel <see cref="NativeList{T}"/> columns: ascending by <paramref name="keys"/>,
        /// reordering <paramref name="parallelValues"/> in lockstep. Suited to small n (low constant overhead).
        /// </summary>
        public static void SortAscendingByUIntKeys(NativeList<uint> keys, NativeList<int> parallelValues)
        {
            for (int i = 1; i < keys.Length; i++)
            {
                uint k = keys[i];
                int v = parallelValues[i];
                int j = i - 1;
                while (j >= 0 && keys[j] > k)
                {
                    keys[j + 1] = keys[j];
                    parallelValues[j + 1] = parallelValues[j];
                    j--;
                }

                keys[j + 1] = k;
                parallelValues[j + 1] = v;
            }
        }
    }
}
