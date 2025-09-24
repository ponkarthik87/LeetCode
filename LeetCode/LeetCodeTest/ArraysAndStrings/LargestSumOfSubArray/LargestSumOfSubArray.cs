namespace LeetCodeTest.ArraysAndStrings.LargestSumOfSubArray
{
    /// <summary>
    /// Finds the largest sum of a subarray of size k.
    /// </summary>
    internal class LargestSumOfSubArray
    {
        /// <summary>
        /// Finds the largest sum of a subarray of size k.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="k">The size of the subarray.</param>
        /// <returns>The largest sum of a subarray of size k.</returns>
        internal int LargestSumOfSubArrayFn(int[] nums, int k)
        {
            var left = 0;
            var right = 0;
            var sum = 0;
            var finalSum = 0;
            while (right < nums.Length)
            {
                sum += nums[right];
                if (right - left == k - 1)
                {
                    finalSum = Math.Max(finalSum, sum);
                    sum -= nums[left];
                    left++;
                }

                right++;
            }

            return finalSum;
        }
    }
}
