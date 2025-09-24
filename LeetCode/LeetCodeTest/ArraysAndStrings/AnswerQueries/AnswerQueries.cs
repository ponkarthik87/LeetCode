namespace LeetCodeTest.ArraysAndStrings.AnswerQueries
{
    /// <summary>
    /// Answers a set of queries about subarrays.
    /// </summary>
    internal class AnswerQueries
    {
        /// <summary>
        /// Given an integer array nums, an array of queries where queries[i] = [x, y], and an integer limit, return a boolean array that represents the answer to each query.
        /// A query is true if the sum of the subarray from x to y is less than limit, and false otherwise.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="queries">The array of queries.</param>
        /// <param name="limit">The limit to compare the sum against.</param>
        /// <returns>A boolean array representing the answers to the queries.</returns>
        internal bool[] AnswerQueriesFn(int[] nums, int[,] queries, int limit)
        {
            var sums = new int[nums.Length];
            sums[0] = nums[0];
            for (var i = 1; i < nums.Length; i++)
            {
                sums[i] = sums[i - 1] + nums[i];
            }

            var result = new bool[queries.Length / 2];
            for (var i = 0; i < queries.Length / 2; i++)
            {
                var x = queries[i, 0];
                var y = queries[i, 1];
                result[i] = x <= y && sums[y] - (x == 0 ? x : sums[x - 1]) < limit;
            }

            return result;
        }
    }
}
