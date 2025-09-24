using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.LargestSumOfSubArray
{
    /// <summary>
    /// Contains tests for the LargestSumOfSubArray class.
    /// </summary>
    public class LargestSumOfSubArrayTest
    {
        /// <summary>
        /// Tests the LargestSumOfSubArrayFn method.
        /// </summary>
        /// <param name="input">The input array of integers.</param>
        /// <param name="k">The size of the subarray.</param>
        /// <param name="expected">The expected largest sum.</param>
        [Theory]
        [ClassData(typeof(LargestSumOfSubArrayTestData))]
        public void LargestSumOfSubArrayInitialTest(int[] input, int k, int expected)
        {
            var largestSumOfSubArray = new LargestSumOfSubArray();
            var actual = largestSumOfSubArray.LargestSumOfSubArrayFn(input, k);
            actual.Should().Be(expected);
        }
    }
}
