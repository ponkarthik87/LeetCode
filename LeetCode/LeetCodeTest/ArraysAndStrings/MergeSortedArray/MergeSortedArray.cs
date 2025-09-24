namespace LeetCodeTest.ArraysAndStrings.MergeSortedArray
{
    /// <summary>
    /// Merges two sorted arrays.
    /// </summary>
    internal class MergeSortedArray
    {
        /// <summary>
        /// Merges two sorted arrays into a single sorted array.
        /// </summary>
        /// <param name="input1">The first sorted array.</param>
        /// <param name="input2">The second sorted array.</param>
        /// <returns>A new sorted array containing all elements from both input arrays.</returns>
        internal int[] MergeSortedArrayFn(int[] input1, int[] input2)
        {
            int[] result = new int[input1.Length + input2.Length];
            int i = 0, j = 0;
            while (i < input1.Length || j < input2.Length)
            {
                if (j == input2.Length || (i < input1.Length && input1[i] < input2[j]))
                {
                    result[i + j] = input1[i];
                    i++;
                }
                else if (i == input1.Length || (j < input2.Length && input1[i] >= input2[j]))
                {
                    result[i + j] = input2[j];
                    j++;
                }
            }

            return result;
        }
    }
}
