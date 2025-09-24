using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.MergeSortedArrayNoReturn88
{
    /// <summary>
    /// Contains tests for the MergeSortedArrayNoReturn88 class.
    /// </summary>
    public class MergeSortedArrayNoReturn88Test
    {
        /// <summary>
        /// Tests the MergeSortedArrayFn method.
        /// </summary>
        /// <param name="nums1">The first sorted array.</param>
        /// <param name="m">The number of elements in nums1.</param>
        /// <param name="nums2">The second sorted array.</param>
        /// <param name="n">The number of elements in nums2.</param>
        /// <param name="expected">The expected merged and sorted array.</param>
        [Theory]
        [ClassData(typeof(MergeSortedArrayNoReturn88TestData))]
        public void MergeSortedArrayInitialTest(int[] nums1, int m, int[] nums2, int n, int[] expected)
        {
            var mergeSortedArray = new MergeSortedArrayNoReturn88();
            var actual = mergeSortedArray.MergeSortedArrayFn(nums1,  m, nums2,  n);
            actual.Should().Equal(expected);
        }
    }
}
