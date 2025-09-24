using FluentAssertions;

namespace LeetCodeTest.Hash.MissingNumber
{
    /// <summary>
    /// Contains tests for the MissingNumber class.
    /// </summary>
    public class MissingNumberTest
    {
        /// <summary>
        /// Tests the MissingNumberFn method.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="expected">The expected missing number.</param>
        [Theory]
        [ClassData(typeof(MissingNumberTestData))]
        public void MissingNumberInitialTest(int[] nums, int expected)
        {
            var missingNumber = new MissingNumber();
            var result = missingNumber.MissingNumberFn(nums);
            result.Should().Be(expected);
        }
    }
}
