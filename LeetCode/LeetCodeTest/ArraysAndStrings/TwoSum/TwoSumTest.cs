using FluentAssertions;

namespace LeetCodeTest.ArraysAndStrings
{
    /// <summary>
    /// Contains tests for the Two Sum problem.
    /// </summary>
    public class TwoSumTest
    {
        /// <summary>
        /// Tests the initial TwoSum implementation.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="target">The target sum.</param>
        /// <param name="expected">The expected array of indices.</param>
        [Theory]
        [ClassData(typeof(TwoSumTestData))]
        public void TwoSumInitialTest(int[] nums, int target, int[] expected)
        {
            var result = TwoSum(nums, target);
            result.Should().Equal(expected);
        }

        /// <summary>
        /// Tests the second TwoSum implementation.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="target">The target sum.</param>
        /// <param name="expected">The expected array of indices.</param>
        [Theory]
        [ClassData(typeof(TwoSumTestData))]
        public void TwoSumSecondTest(int[] nums, int target, int[] expected)
        {
            var result = TwoSum1(nums, target);
            result.Should().Equal(expected);
        }

        /// <summary>
        /// Finds two numbers in an array that add up to a specific target.
        /// This implementation uses a dictionary to store the numbers and their indices.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="target">The target sum.</param>
        /// <returns>An array containing the indices of the two numbers, or null if no solution is found.</returns>
        int[]? TwoSum1(int[] nums, int target)
        {
            Dictionary<int, int> dict = new();
            for (var first = 0; first < nums.Length; first++)
            {
                var finder = target - nums[first];

                if (dict.ContainsKey(finder))
                {
                    return new[] { dict[finder], first };
                }
                else if (!dict.ContainsKey(nums[first]))
                {
                    dict.Add(nums[first], first);
                }
            }

            return null;
        }

        /// <summary>
        /// Finds two numbers in an array that add up to a specific target.
        /// This implementation uses nested loops to find the two numbers.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <param name="target">The target sum.</param>
        /// <returns>An array containing the indices of the two numbers, or null if no solution is found.</returns>
        int[]? TwoSum(int[] nums, int target)
        {
            for (var first = 0; first < nums.Length; first++)
            {
                var secondback = 1;
                for (var second = first + 1; secondback <= (nums.Length - first) / 2; second++, secondback++)
                {
                    if (nums[first] + nums[second] == target)
                    {
                        return new[] { first, second };
                    }

                    if (nums.Length - secondback > second && nums[first] + nums[^secondback] == target)
                    {
                        return new[] { first, nums.Length - secondback };
                    }
                }
            }

            return null;
        }
    }
}
