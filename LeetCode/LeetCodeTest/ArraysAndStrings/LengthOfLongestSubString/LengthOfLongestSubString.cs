namespace LeetCodeTest.ArraysAndStrings.LengthOfLongestSubString
{
    /// <summary>
    /// Finds the length of the longest substring of ones.
    /// </summary>
    internal class LengthOfLongestSubString
    {
        /// <summary>
        /// Finds the length of the longest substring of ones in a binary string.
        /// </summary>
        /// <param name="input">The input binary string.</param>
        /// <returns>The length of the longest substring of ones.</returns>
        internal int LengthOfLongestSubStringFn(string input)
        {
            var left = 0;
            var right = 0;
            var length = 0;
            var finalLength = 0;
            var isFirstZero = true;
            while (right < input.Length)
            {
                if (input[right] == '0')
                {
                    if (isFirstZero)
                    {
                        left = right;
                        isFirstZero = false;
                    }
                    else
                    {
                        length = right - (left + 1);
                        left = right;
                    }
                }

                right++;
                length++;
                finalLength = finalLength > length ? finalLength : length;
            }

            return finalLength;
        }
    }
}
