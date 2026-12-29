public class Solution {
    public int LengthOfLongestSubstring(string s) {
        if (s.Length < 2)
        {
            return s.Length;
        }

        var maxLength = 1;

        var i = 0;
        var j = 1;
        var charsInSubstring = new HashSet<char> { s[i] };

        while (j < s.Length)
        {
            if (charsInSubstring.Contains(s[j]))
            {
                maxLength = Math.Max(charsInSubstring.Count, maxLength);
                charsInSubstring.Remove(s[i]);
                i++;
            }
            else
            {
                charsInSubstring.Add(s[j]);
                j++;
            }
        }

        return Math.Max(charsInSubstring.Count, maxLength);
    }
}
