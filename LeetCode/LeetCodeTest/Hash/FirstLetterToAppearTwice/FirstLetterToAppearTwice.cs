namespace LeetCodeTest.Hash.FirstLetterToAppearTwice
{
    /// <summary>
    /// Finds the first letter that appears twice in a string.
    /// </summary>
    internal class FirstLetterToAppearTwice
    {
        /// <summary>
        /// Given a string s consisting of lowercase English letters, return the first letter to appear twice.
        /// </summary>
        /// <param name="s">The input string.</param>
        /// <returns>The first letter that appears twice.</returns>
        internal char FirstLetterToAppearTwiceFn(string s)
        {
            Dictionary<char, int> collection = new();
            foreach (var key in s)
            {
                if (collection.ContainsKey(key))
                {
                    collection[key] += 1;
                    if (collection[key] == 2) return key;
                }
                else
                {
                    collection.Add(key, 1);
                }
            }

            return default;
        }
    }
}
