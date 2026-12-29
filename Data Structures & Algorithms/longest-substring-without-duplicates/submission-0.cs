public class Solution {
    public int LengthOfLongestSubstring(string s) {
        var longestLength = 0;
        var charSet = new HashSet<char>();

        var i = 0;
        for (int j = 0; j < s.Length; j++)
        {
            while (charSet.Contains(s[j]))
            {
                charSet.Remove(s[i]);
                i++;
            }

            charSet.Add(s[j]);
            var length = j - i + 1;
            if (length > longestLength)
            {
                longestLength = length;
            }
        }

        return longestLength;
    }
}
