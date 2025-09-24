using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.RunningSumOf1DArray
{
    /// <summary>
    /// Contains tests for the RunningSumOf1DArray class.
    /// </summary>
    public class RunningSumOf1DArrayTest
    {
        /// <summary>
        /// Tests the RunningSumOf1DArrayFn method.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="expected">The expected running sum array.</param>
        [Theory]
        [ClassData(typeof(RunningSumOf1DArrayTestData))]
        public void RunningSumOf1DArrayInitialTest(int[] nums, int[] expected)
        {
            var runningSumOf1DArray = new RunningSumOf1DArray();
            var actual = runningSumOf1DArray.RunningSumOf1DArrayFn(nums);
            actual.Should().Equal(expected);
        }
    }
}
