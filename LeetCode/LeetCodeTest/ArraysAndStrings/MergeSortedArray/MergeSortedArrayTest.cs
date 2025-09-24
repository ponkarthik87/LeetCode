using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings.MergeSortedArray
{
    /// <summary>
    /// Contains tests for the MergeSortedArray class.
    /// </summary>
    public class MergeSortedArrayTest
    {
        /// <summary>
        /// Tests the MergeSortedArrayFn method.
        /// </summary>
        /// <param name="input1">The first sorted array.</param>
        /// <param name="input2">The second sorted array.</param>
        /// <param name="expected">The expected merged and sorted array.</param>
        [Theory]
        [ClassData(typeof(MergeSortedArrayTestData))]
        public void MergeSortedArrayInitialTest(int[] input1, int[] input2, int[] expected)
        {
            var mergeSortedArray = new MergeSortedArray();
            var actual = mergeSortedArray.MergeSortedArrayFn(input1, input2);
            actual.Should().Equal(expected);
        }
    }
}
