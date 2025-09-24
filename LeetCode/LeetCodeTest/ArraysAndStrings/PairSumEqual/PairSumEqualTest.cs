using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.PairSumEqual
{
    /// <summary>
    /// Contains tests for the PairSumEqual class.
    /// </summary>
    public class PairSumEqualTest
    {
        /// <summary>
        /// Tests the PairSumEqualFn method.
        /// </summary>
        /// <param name="input">The sorted input array of integers.</param>
        /// <param name="target">The target sum.</param>
        /// <param name="expected">The expected pair of numbers.</param>
        [Theory]
        [ClassData(typeof(PairSumEqualTestData))]
        public void PairSumEqualInitialTest(int[] input, int target, int[] expected)
        {
            var pairSumEqual = new PairSumEqual();
            var actual = pairSumEqual.PairSumEqualFn(input, target);
            actual.Should().Equal(expected);
        }
    }
}
