namespace LeetCodeTest.ArraysAndStrings.PairSumEqual
{
    /// <summary>
    /// Finds a pair of numbers in a sorted array that sum up to a given target.
    /// </summary>
    internal class PairSumEqual
    {
        /// <summary>
        /// Finds a pair of numbers in a sorted array that sum up to a given target.
        /// </summary>
        /// <param name="input">The sorted input array of integers.</param>
        /// <param name="target">The target sum.</param>
        /// <returns>An array containing the pair of numbers, or an empty array if no such pair is found.</returns>
        internal int[] PairSumEqualFn(int[] input, int target)
        {
            for (int left = 0, right = input.Length - 1; left < right;)
            {
                if (input[left] + input[right] == target)
                {
                    return new[] { input[left], input[right] };
                }
                if (input[left] + input[right] < target)
                {
                    left++;
                }

                if (input[left] + input[right] > target)
                {
                    right--;
                }
            }
            return Array.Empty<int>();
        }
    }
}
