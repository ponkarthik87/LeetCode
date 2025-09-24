using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.NumSubarrayProductLessThanK
{
    /// <summary>
    /// Contains tests for the NumSubarrayProductLessThanK class.
    /// </summary>
    public class NumSubarrayProductLessThanKTest
    {
        /// <summary>
        /// Tests the NumSubarrayProductLessThanKFn method.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="k">The value to compare the product against.</param>
        /// <param name="expected">The expected number of subarrays.</param>
        [Theory]
        [ClassData(typeof(NumSubarrayProductLessThanKTestData))]
        public void NumSubarrayProductLessThanKInitialTest(int[] nums, int k, int expected)
        {
            var numSubarrayProductLessThanK = new NumSubarrayProductLessThanK();
            var actual = numSubarrayProductLessThanK.NumSubarrayProductLessThanKFn(nums,k);
            actual.Should().Be(expected);
        }
        
        /// <summary>
        /// Tests the NumSubarrayProductLessThanKFn1 method.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="k">The value to compare the product against.</param>
        /// <param name="expected">The expected number of subarrays.</param>
        [Theory]
        [ClassData(typeof(NumSubarrayProductLessThanKTestData))]
        public void NumSubarrayProductLessThanKNewTest(int[] nums, int k, int expected)
        {
            var numSubarrayProductLessThanK = new NumSubarrayProductLessThanK();
            var actual = numSubarrayProductLessThanK.NumSubarrayProductLessThanKFn1(nums,k);
            actual.Should().Be(expected);
        }
    }
}
