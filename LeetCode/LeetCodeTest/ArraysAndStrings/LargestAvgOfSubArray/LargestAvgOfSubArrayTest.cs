using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.LargestAvgOfSubArray
{
    /// <summary>
    /// Contains tests for the LargestAvgOfSubArray class.
    /// </summary>
    public class LargestAvgOfSubArrayTest
    {
        /// <summary>
        /// Tests the LargestAvgOfSubArrayFn method.
        /// </summary>
        /// <param name="input">The input array of integers.</param>
        /// <param name="k">The size of the subarray.</param>
        /// <param name="expected">The expected largest average.</param>
        [Theory]
        [ClassData(typeof(LargestAvgOfSubArrayTestData))]
        public void LargestAvgOfSubArrayInitialTest(int[] input, int k, double expected)
        {
            var largestAvgOfSubArray = new LargestAvgOfSubArray();
            var actual = largestAvgOfSubArray.LargestAvgOfSubArrayFn(input, k);
            actual.Should().Be(expected);
        }
    }
}
