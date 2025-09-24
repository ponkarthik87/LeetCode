using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.RunningSumOf1D
{
    /// <summary>
    /// Contains tests for the RunningSumOf1D class.
    /// </summary>
    public class RunningSumOf1DTest
    {
        /// <summary>
        /// Tests the RunningSumFn method.
        /// </summary>
        /// <param name="input">The input array of integers.</param>
        /// <param name="expected">The expected running sum array.</param>
        [Theory]
        [ClassData(typeof(RunningSumOf1DTestData))]
        public void RunningSumOf1DInitialTest(int[] input, int[] expected)
        {
            var runningSumOf1D = new RunningSumOf1D();
            var actual = runningSumOf1D.RunningSumFn(input);
            actual.Should().Equal(expected);
        }
    }
}
