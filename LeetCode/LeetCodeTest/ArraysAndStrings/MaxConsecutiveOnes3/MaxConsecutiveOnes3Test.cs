using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.MaxConsecutiveOnes3
{
    /// <summary>
    /// Contains tests for the MaxConsecutiveOnes3 class.
    /// </summary>
    public class MaxConsecutiveOnes3Test
    {
        /// <summary>
        /// Tests the MaxConsecutiveOnes3Fn method.
        /// </summary>
        /// <param name="input">The input array of integers.</param>
        /// <param name="k">The maximum number of zeros allowed.</param>
        /// <param name="expected">The expected length of the longest subarray.</param>
        [Theory]
        [ClassData(typeof(MaxConsecutiveOnes3TestData))]
        public void MaxConsecutiveOnes3InitialTest(int[] input, int k, int expected)
        {
            var maxConsecutiveOnes3 = new MaxConsecutiveOnes3();
            var actual = maxConsecutiveOnes3.MaxConsecutiveOnes3Fn(input,k);
            actual.Should().Be(expected);
        }
    }
}
