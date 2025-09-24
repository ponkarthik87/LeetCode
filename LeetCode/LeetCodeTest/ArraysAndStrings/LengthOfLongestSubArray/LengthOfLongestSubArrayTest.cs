using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.LengthOfLongestSubArray
{
    /// <summary>
    /// Contains tests for the LengthOfLongestSubArray class.
    /// </summary>
    public class LengthOfLongestSubArrayTest
    {
        /// <summary>
        /// Tests the LengthOfLongestSubArrayFn method.
        /// </summary>
        /// <param name="input">The input array of integers.</param>
        /// <param name="k">The maximum sum of the subarray.</param>
        /// <param name="expected">The expected length of the longest subarray.</param>
        [Theory]
        [ClassData(typeof(LengthOfLongestSubArrayTestData))]
        public void LengthOfLongestSubArrayInitialTest(int[] input, int k, int expected)
        {
            var lengthOfLongestSubArray = new LengthOfLongestSubArray();
            var actual = lengthOfLongestSubArray.LengthOfLongestSubArrayFn(input, k);
            actual.Should().Be(expected);
        }

        /// <summary>
        /// Tests the LengthOfLongestSubArrayFn1 method.
        /// </summary>
        [Fact]
        public void LengthOfLongestSubArrayNewTest()
        {
            var lengthOfLongestSubArray = new LengthOfLongestSubArray();
            var actual = lengthOfLongestSubArray.LengthOfLongestSubArrayFn1(new []{3, 1, 2, 7, 4, 2, 1, 1, 5}, 8);
            actual.Should().Be(4);
        }
    }
}
