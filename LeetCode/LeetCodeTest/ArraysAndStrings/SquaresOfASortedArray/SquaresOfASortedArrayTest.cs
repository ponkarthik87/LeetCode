using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.SquaresOfASortedArray
{
    /// <summary>
    /// Contains tests for the SquaresOfASortedArray class.
    /// </summary>
    public class SquaresOfASortedArrayTest
    {
        /// <summary>
        /// Tests the SquaresOfASortedArrayFn method.
        /// </summary>
        /// <param name="input">The sorted input array of integers.</param>
        /// <param name="expected">The expected array of squared and sorted integers.</param>
        [Theory]
        [ClassData(typeof(SquaresOfASortedArrayTestData))]
        public void SquaresOfASortedArrayInitialTest(int[] input, int[] expected)
        {
            var squaresOfASortedArray = new SquaresOfASortedArray();
            var actual = squaresOfASortedArray.SquaresOfASortedArrayFn(input);
            actual.Should().Equal(expected);
        }

        // [Theory]
        // [ClassData(typeof(SquaresOfASortedArrayTestData))]
        // public void SquaresOfASortedArrayNewTest(char[] input, char[] expected)
        // {
        //     SquaresOfASortedArray SquaresOfASortedArray = new();
        //     var actual = SquaresOfASortedArray.SquaresOfASortedArrayNewFn(input);
        //     actual.Should().Equal(expected);
        // }
    }
}
