namespace LeetCodeTest.ArraysAndStrings.RunningSumOf1DArray
{
    /// <summary>
    /// Calculates the running sum of a 1D array.
    /// </summary>
    internal class RunningSumOf1DArray
    {
        /// <summary>
        /// Calculates the running sum of a 1D array.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <returns>The running sum of the input array.</returns>
        internal int[] RunningSumOf1DArrayFn(int[] nums)
        {
            for (var i = 1; i < nums.Length; i++)
            {
                nums[i] = nums[i - 1] + nums[i];
            }

            return nums;
        }
    }
}
