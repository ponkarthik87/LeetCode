namespace LeetCodeTest.Hash.CountingElements
{
    /// <summary>
    /// Counts elements x such that x + 1 is also in the array.
    /// </summary>
    internal class CountingElements
    {
        /// <summary>
        /// Given an integer array arr, count how many elements x there are, such that x + 1 is also in arr.
        /// If there are duplicates in arr, count them separately.
        /// </summary>
        /// <param name="arr">The input array of integers.</param>
        /// <returns>The number of elements that meet the criteria.</returns>
        internal int CountingElementsFn(int[] arr)
        {
            var collection = arr.GroupBy(x => x).Select(x => new { x.Key, value = x.Count() }).ToDictionary(x => x.Key, x => x.value);
            return collection.Sum(x => collection.ContainsKey(x.Key + 1) ? collection[x.Key] : 0);
        }
    }
}
