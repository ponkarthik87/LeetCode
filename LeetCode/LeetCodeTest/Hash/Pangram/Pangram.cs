namespace LeetCodeTest.Hash.Pangram
{
    /// <summary>
    /// Checks if a string is a pangram.
    /// </summary>
    internal class Pangram
    {
        /// <summary>
        /// A pangram is a sentence where every letter of the English alphabet appears at least once.
        /// Given a string sentence containing only lowercase English letters, return true if sentence is a pangram, or false otherwise.
        /// </summary>
        /// <param name="s">The input string.</param>
        /// <returns>True if the string is a pangram, false otherwise.</returns>
        internal bool PangramFn(string s)
        {
            return s.Select(x => x).ToHashSet().Count == 26;
        }
    }
}
