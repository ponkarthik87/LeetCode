namespace LeetCodeTest.Hash.NotOnePlusOrMinus
{
    /// <summary>
    /// Finds all numbers in an array that do not have x + 1 or x - 1 in the array.
    /// </summary>
    internal class NotOnePlusOrMinus
    {
        /// <summary>
        /// Finds all numbers in an array that do not have x + 1 or x - 1 in the array.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <returns>A list of integers that meet the criteria.</returns>
        internal List<int> NotOnePlusOrMinusFn(int[] nums)
        {
            var collection = nums.Select(x => x).ToHashSet();
            return collection.Where(key => !collection.Contains(key - 1) && !collection.Contains(key + 1)).ToList();
        }
    }
}
