using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.AnswerQueries
{
    /// <summary>
    /// Contains tests for the AnswerQueries class.
    /// </summary>
    public class AnswerQueriesTest
    {
        /// <summary>
        /// Tests the AnswerQueriesFn method.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="queries">The array of queries.</param>
        /// <param name="limit">The limit to compare the sum against.</param>
        /// <param name="expected">The expected boolean array of answers.</param>
        [Theory]
        [ClassData(typeof(AnswerQueriesTestData))]
        public void AnswerQueriesInitialTest(int[] nums, int[,] queries, int limit, bool[] expected)
        {
            var answerQueries = new AnswerQueries();
            var actual = answerQueries.AnswerQueriesFn(nums, queries, limit);
            actual.Should().Equal(expected);
        }
    }
}
