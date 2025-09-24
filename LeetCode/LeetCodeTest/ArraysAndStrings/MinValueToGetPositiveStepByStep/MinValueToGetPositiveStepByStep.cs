namespace LeetCodeTest.ArraysAndStrings.MinValueToGetPositiveStepByStep
{
    /// <summary>
    /// Solves the "Minimum Value to Get Positive Step by Step Sum" problem.
    /// </summary>
    internal class MinValueToGetPositiveStepByStep
    {
        /// <summary>
        /// Calculates the minimum value to get a positive step-by-step sum.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <returns>The minimum positive start value.</returns>
        internal int MinValueToGetPositiveStepByStepFn(int[] nums)
        {
            var minValue = nums[0];
            for (var i = 1; i < nums?.Length; i++)
            {
                nums[i] += nums[i - 1];
                minValue = Math.Min(minValue, nums[i]);
            }

            if (minValue >= 0) return 1;

            return (-minValue) + 1;
        }
    }
}
