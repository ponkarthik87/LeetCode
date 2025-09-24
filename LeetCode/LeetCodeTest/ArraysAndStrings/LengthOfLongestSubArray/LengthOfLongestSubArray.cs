namespace LeetCodeTest.ArraysAndStrings.LengthOfLongestSubArray
{
    /// <summary>
    /// Finds the length of the longest subarray with a sum less than or equal to k.
    /// </summary>
    internal class LengthOfLongestSubArray
    {
        /// <summary>
        /// Finds the length of the longest subarray with a sum less than or equal to k.
        /// This implementation is buggy and does not produce the correct result.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="k">The maximum sum of the subarray.</param>
        /// <returns>The length of the longest subarray.</returns>
        internal int LengthOfLongestSubArrayFn(int[] nums, int k)
        {
            var left = 0;
            var right = 0;
            var sum = 0;
            var length = 0;
            var finalLength = 0;
            while (right < nums.Length)
            {
                if (k >= sum)
                {
                    sum += nums[right];
                    right++;
                    length++;
                    finalLength = finalLength > length ? finalLength : length;
                }
                else
                {
                    length--;
                    sum -= nums[left];
                    left++;
                }
            }

            return finalLength - 1;
        }
        
        /// <summary>
        /// Finds the length of the longest subarray with a sum less than or equal to k.
        /// This is a correct implementation.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="k">The maximum sum of the subarray.</param>
        /// <returns>The length of the longest subarray.</returns>
        internal int LengthOfLongestSubArrayFn1(int[] nums, int k)
        {
            var left = 0;
            var curr = 0;
            var ans = 0;

            for (var right = 0; right < nums.Length; right++) {
                curr += nums[right];
                while (curr > k) {
                    curr -= nums[left];
                    left++;
                }

                ans = Math.Max(ans, right - left + 1);
            }

            return ans;
        }
    }
}
