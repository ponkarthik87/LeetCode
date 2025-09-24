namespace LeetCodeTest.ArraysAndStrings.IsSequence
{
    /// <summary>
    /// Checks if a string is a subsequence of another string.
    /// </summary>
    internal class IsSequence
    {
        /// <summary>
        /// Checks if string s is a subsequence of string t.
        /// </summary>
        /// <param name="s">The potential subsequence.</param>
        /// <param name="t">The string to check against.</param>
        /// <returns>True if s is a subsequence of t, false otherwise.</returns>
        internal bool IsSubsequenceFn(string s, string t)
        {
            if (s.Length == 0) return true;
            if (s.Length == t.Length) return t == s;
            if (s.Length > t.Length) return false;
            for (int i = 0, j = 0; i < t.Length; i++)
            {
                if (t[i] == s[j])
                {
                    j++;
                    if (s.Length == j)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
