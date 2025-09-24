namespace LeetCodeTest.ArraysAndStrings.NumSubarrayProductLessThanK
{
    /// <summary>
    /// Finds the number of subarrays where the product of all elements is less than k.
    /// </summary>
    internal class NumSubarrayProductLessThanK
    {
        /// <summary>
        /// Finds the number of subarrays where the product of all elements is less than k.
        /// This implementation is buggy and does not produce the correct result.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="k">The value to compare the product against.</param>
        /// <returns>The number of subarrays.</returns>
        internal int NumSubarrayProductLessThanKFn(int[] nums, int k)
        {
            var left = 0;
            var right = 0;
            var sum = 1;
            var length = 0;
            while (right < nums.Length && left < nums.Length)
            {
                sum *= nums[right];
                if (sum < k)
                {
                    length++;
                    right++;
                }
                else
                {
                    sum = 1;
                    left++;
                    right = left;
                }

                if (right == nums.Length && right != left)
                {
                    sum = 1;
                    left++;
                    right = left;
                }
            }

            return length;
        }

        /// <summary>
        /// Finds the number of subarrays where the product of all elements is less than k.
        /// This is a correct implementation.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="k">The value to compare the product against.</param>
        /// <returns>The number of subarrays.</returns>
        internal int NumSubarrayProductLessThanKFn1(int[] nums, int k)
        {
            if (k <= 1)
            {
                return 0;
            }

            var ans = 0;
            var left = 0;
            var curr = 1;

            for (var right = 0; right < nums.Length; right++)
            {
                curr *= nums[right];
                while (left <= right && curr >= k)
                {
                    curr /= nums[left];
                    left++;
                }

                ans += right - left + 1;
            }

            return ans;
        }
    }
}
