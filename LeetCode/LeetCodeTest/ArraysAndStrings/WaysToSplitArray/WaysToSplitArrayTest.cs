using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.WaysToSplitArray
{
    /// <summary>
    /// Contains tests for the WaysToSplitArray class.
    /// </summary>
    public class WaysToSplitArrayTest
    {
        /// <summary>
        /// Tests the WaysToSplitArrayFn method.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="expected">The expected number of ways to split the array.</param>
        [Theory]
        [ClassData(typeof(WaysToSplitArrayTestData))]
        public void WaysToSplitArrayInitialTest(int[] nums, int expected)
        {
            var waysToSplitArray = new WaysToSplitArray();
            var actual = waysToSplitArray.WaysToSplitArrayFn(nums);
            actual.Should().Be(expected);
        }
    }
}
