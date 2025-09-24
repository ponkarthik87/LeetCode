using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.LengthOfLongestSubString
{
    /// <summary>
    /// Contains tests for the LengthOfLongestSubString class.
    /// </summary>
    public class LengthOfLongestSubStringTest
    {
        /// <summary>
        /// Tests the LengthOfLongestSubStringFn method.
        /// </summary>
        /// <param name="input">The input binary string.</param>
        /// <param name="expected">The expected length of the longest substring of ones.</param>
        [Theory]
        [ClassData(typeof(LengthOfLongestSubStringTestData))]
        public void LengthOfLongestSubArrayInitialTest(string input, int expected)
        {
            var lengthOfLongestSubString = new LengthOfLongestSubString();
            var actual = lengthOfLongestSubString.LengthOfLongestSubStringFn(input);
            actual.Should().Be(expected);
        }
    }
}
