using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.IsSequence
{
    /// <summary>
    /// Contains tests for the IsSequence class.
    /// </summary>
    public class IsSequenceTest
    {
        /// <summary>
        /// Tests the IsSubsequenceFn method.
        /// </summary>
        /// <param name="s">The potential subsequence.</param>
        /// <param name="t">The string to check against.</param>
        /// <param name="expected">The expected result.</param>
        [Theory]
        [ClassData(typeof(IsSequenceTestData))]
        public void IsSequenceTestInitialTest(string s, string t, bool expected)
        {
            var isSequence = new IsSequence();
            var actual = isSequence.IsSubsequenceFn(s, t);
            actual.Should().Be(expected);
        }
    }
}
