namespace LeetCodeTest.ArraysAndStrings.LargestAvgOfSubArray
{
    /// <summary>
    /// Finds the largest average of a subarray of size k.
    /// </summary>
    internal class LargestAvgOfSubArray
    {
        /// <summary>
        /// Finds the largest average of a subarray of size k.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="k">The size of the subarray.</param>
        /// <returns>The largest average of a subarray of size k.</returns>
        internal double LargestAvgOfSubArrayFn(int[] nums, int k)
        {
            var left = 0;
            var right = 0;
            var sum = 0;
            double finalSum = 0;
            while (right < nums.Length)
            {
                sum += nums[right];
                if (right - left == k - 1)
                {
                    finalSum = left == 0 ? sum : Math.Max(finalSum, sum);
                    sum -= nums[left];
                    left++;
                }

                right++;
            }

            return finalSum / k;
        }
    }
}
