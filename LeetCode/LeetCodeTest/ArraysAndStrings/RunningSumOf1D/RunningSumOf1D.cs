namespace LeetCodeTest.ArraysAndStrings.RunningSumOf1D
{
    /// <summary>
    /// Calculates the running sum of a 1D array.
    /// </summary>
    internal class RunningSumOf1D
    {
        /// <summary>
        /// Calculates the running sum of a 1D array.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <returns>The running sum of the input array.</returns>
        internal int[]? RunningSumFn(int[]? nums)
        {
            for (var i = 1; i < nums?.Length; i++)
            {
                nums[i] += nums[i - 1];
            }

            return nums;
        }
    }
}
