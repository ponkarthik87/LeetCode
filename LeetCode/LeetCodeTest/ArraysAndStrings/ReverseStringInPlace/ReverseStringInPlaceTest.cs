using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.ReverseStringInPlace
{
    /// <summary>
    /// Contains tests for the ReverseStringInPlace class.
    /// </summary>
    public class ReverseStringInPlaceTest
    {
        /// <summary>
        /// Tests the ReverseStringInPlaceFn method.
        /// </summary>
        /// <param name="input">The character array representing the string.</param>
        /// <param name="expected">The expected reversed character array.</param>
        [Theory]
        [ClassData(typeof(ReverseStringInPlaceTestData))]
        public void ReverseStringInPlaceInitialTest(char[] input, char[] expected)
        {
            var reverseStringInPlace = new ReverseStringInPlace();
            var actual = reverseStringInPlace.ReverseStringInPlaceFn(input);
            actual.Should().Equal(expected);
        }

        /// <summary>
        /// Tests the ReverseStringInPlaceNewFn method.
        /// </summary>
        /// <param name="input">The character array representing the string.</param>
        /// <param name="expected">The expected reversed character array.</param>
        [Theory]
        [ClassData(typeof(ReverseStringInPlaceTestData))]
        public void ReverseStringInPlaceNewTest(char[] input, char[] expected)
        {
            var reverseStringInPlace = new ReverseStringInPlace();
            var actual = reverseStringInPlace.ReverseStringInPlaceNewFn(input);
            actual.Should().Equal(expected);
        }
    }
}
