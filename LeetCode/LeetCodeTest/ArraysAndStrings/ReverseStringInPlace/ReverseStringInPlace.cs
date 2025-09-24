namespace LeetCodeTest.ArraysAndStrings.ReverseStringInPlace
{
    /// <summary>
    /// Reverses a string in place.
    /// </summary>
    internal class ReverseStringInPlace
    {
        /// <summary>
        /// Reverses a string in place using a for loop.
        /// </summary>
        /// <param name="s">The character array representing the string.</param>
        /// <returns>The reversed character array.</returns>
        public char[] ReverseStringInPlaceFn(char[] s)
        {
            for (int i = 0, j = s.Length - 1; i < s.Length; i++, j--)
            {
                if (i >= j) break;
                (s[i], s[j]) = (s[j], s[i]);
            }

            return s;
        }

        /// <summary>
        /// Reverses a string in place using a while loop.
        /// </summary>
        /// <param name="s">The character array representing the string.</param>
        /// <returns>The reversed character array.</returns>
        public char[] ReverseStringInPlaceNewFn(char[] s)
        {
            var i = 0;
            var j = s.Length - 1;
            while (i < j)
            {
                (s[i], s[j]) = (s[j], s[i]);
                i++;
                j--;
            }
            return s;
        }
    }
}
