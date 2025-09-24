namespace LeetCodeTest.ArraysAndStrings.MergeSortedArrayNoReturn88
{
    /// <summary>
    /// Merges two sorted arrays into the first array.
    /// </summary>
    internal class MergeSortedArrayNoReturn88
    {
        /// <summary>
        /// Merges two sorted arrays, nums2 into nums1. The result is stored in nums1.
        /// This implementation is overly complex and potentially buggy.
        /// </summary>
        /// <param name="nums1">The first sorted array, with enough space to hold both arrays.</param>
        /// <param name="m">The number of elements in nums1.</param>
        /// <param name="nums2">The second sorted array.</param>
        /// <param name="n">The number of elements in nums2.</param>
        /// <returns>The merged and sorted array (nums1).</returns>
        internal int[] MergeSortedArrayFn(int[] nums1, int m, int[] nums2, int n)
        {
            var copyNums1 = new int[m];
            int left = 0, right = 0;
            if (m != 0)
            {
                copyNums1[left] = nums1[left];
            }

            while (left + right < m + n)
            {
                if (left == m)
                {
                    nums1[left + right] = nums2[right];
                    right++;
                }
                else if (right == n)
                {
                    nums1[left + right] = copyNums1[left];
                    left++;
                }

                else if (copyNums1[left] < nums2[right])
                {
                    nums1[left + right] = copyNums1[left];
                    left++;
                }
                else if (copyNums1[left] > nums2[right])
                {
                    nums1[left + right] = nums2[right];
                    right++;
                }
                else
                {
                    nums1[left + right] = copyNums1[left];
                    left++;
                    if (left + right < m)
                    {
                        copyNums1[left + right] = nums1[left + right];
                    }

                    nums1[left + right] = nums2[right];
                    right++;
                }

                if (left + right < m)
                {
                    copyNums1[left + right] = nums1[left + right];
                }
            }

            return nums1;
        }
    }
}
