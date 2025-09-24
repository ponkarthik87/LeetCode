using FluentAssertions;

namespace LeetCodeTest.Hash.CountingElements
{
    /// <summary>
    /// Contains tests for the CountingElements class.
    /// </summary>
    public class CountingElementsTest
    {
        /// <summary>
        /// Tests the CountingElementsFn method.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="expected">The expected count.</param>
        [Theory]
        [ClassData(typeof(CountingElementsTestData))]
        public void CountingElementsInitialTest(int[] nums, int expected)
        {
            var countingElements = new CountingElements();
            var result = countingElements.CountingElementsFn(nums);
            result.Should().Be(expected);
        }
    }
}
