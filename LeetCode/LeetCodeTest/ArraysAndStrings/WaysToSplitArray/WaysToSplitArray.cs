namespace LeetCodeTest.ArraysAndStrings.WaysToSplitArray
{
    /// <summary>
    /// Finds the number of ways to split an array.
    /// </summary>
    internal class WaysToSplitArray
    {
        /// <summary>
        /// Given an integer array nums, find the number of ways to split the array into two parts such that the sum of the first part is greater than or equal to the sum of the second part. The second part must contain at least one number.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <returns>The number of ways to split the array.</returns>
        internal int WaysToSplitArrayFn(int[] nums)
        {
            var sums = new long[nums.Length];
            sums[0] = nums[0];
            for (var i = 1; i < nums.Length; i++)
            {
                sums[i] = sums[i - 1] + nums[i];
            }

            var length = sums.Length - 1;
            var result = 0;
            for (var i = 0; i < length; i++)
            {
                if (sums[i] >= sums[length] - sums[i])
                {
                    result++;
                }
            }

            return result;
        }
    }
}
