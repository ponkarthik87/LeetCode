using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.MinValueToGetPositiveStepByStep
{
    /// <summary>
    /// Contains tests for the MinValueToGetPositiveStepByStep class.
    /// </summary>
    public class MinValueToGetPositiveStepByStepTest
    {
        /// <summary>
        /// Tests the MinValueToGetPositiveStepByStepFn method.
        /// </summary>
        /// <param name="input">The input array of integers.</param>
        /// <param name="expected">The expected minimum positive start value.</param>
        [Theory]
        [ClassData(typeof(MinValueToGetPositiveStepByStepTestData))]
        public void MinValueToGetPositiveStepByStepInitialTest(int[] input, int expected)
        {
            var minValueToGetPositiveStepByStep = new MinValueToGetPositiveStepByStep();
            var actual = minValueToGetPositiveStepByStep.MinValueToGetPositiveStepByStepFn(input);
            actual.Should().Be(expected);
        }
    }
}
