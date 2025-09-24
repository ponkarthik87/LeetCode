namespace LeetCodeTest.Hash.MissingNumber
{
    /// <summary>
    /// Finds the missing number in an array.
    /// </summary>
    internal class MissingNumber
    {
        /// <summary>
        /// Given an array nums containing n distinct numbers in the range [0, n], return the only number in the range that is missing from the array.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <returns>The missing number.</returns>
        internal int MissingNumberFn(int[] nums)
        {
            var collection = nums.Select(x => x).ToHashSet();
            return Enumerable.Range(0, nums.Length + 1).FirstOrDefault(x => !collection.Contains(x));
        }
    }
}
