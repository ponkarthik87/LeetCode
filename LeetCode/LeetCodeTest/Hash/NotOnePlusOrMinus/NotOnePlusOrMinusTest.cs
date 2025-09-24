using FluentAssertions;

namespace LeetCodeTest.Hash.NotOnePlusOrMinus
{
    /// <summary>
    /// Contains tests for the NotOnePlusOrMinus class.
    /// </summary>
    public class NotOnePlusOrMinusTest
    {
        /// <summary>
        /// Tests the NotOnePlusOrMinusFn method.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="expected">The expected list of integers.</param>
        [Theory]
        [ClassData(typeof(NotOnePlusOrMinusTestData))]
        public void NotOnePlusOrMinusInitialTest(int[] nums, List<int> expected)
        {
            var notOnePlusOrMinus = new NotOnePlusOrMinus();
            var result = notOnePlusOrMinus.NotOnePlusOrMinusFn(nums);
            result.Should().Equal(expected);
        }
    }
}
