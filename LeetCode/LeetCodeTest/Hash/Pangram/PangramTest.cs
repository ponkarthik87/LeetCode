using FluentAssertions;
using LeetCodeTest.ArraysAndStrings;

namespace LeetCodeTest.Hash.Pangram
{
    /// <summary>
    /// Contains tests for the Pangram class.
    /// </summary>
    public class PangramTest
    {
        /// <summary>
        /// Tests the PangramFn method.
        /// </summary>
        /// <param name="s">The input string.</param>
        /// <param name="expected">The expected result.</param>
        [Theory]
        [ClassData(typeof(PangramTestData))]
        public void PangramInitialTest(string s, bool expected)
        {
            var pangram = new Pangram();
            var result = pangram.PangramFn(s);
            result.Should().Be(expected);
        }
    }
}
