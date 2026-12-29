public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
        {
            return false;
        }

        // tally char occurrences in S
        var charsToOccurrencesS = new Dictionary<char, int>();
        foreach (var c in s.ToCharArray())
        {
            if (!charsToOccurrencesS.ContainsKey(c))
            {
                charsToOccurrencesS[c] = 1;
            }
            else
            {
                charsToOccurrencesS[c]++;
            }
        }

        // tally char occurrences in T
        var charsToOccurrencesT = new Dictionary<char, int>();
        foreach (var c in t.ToCharArray())
        {
            if (!charsToOccurrencesT.ContainsKey(c))
            {
                charsToOccurrencesT[c] = 1;
            }
            else
            {
                charsToOccurrencesT[c]++;
            }
        }

        // if num of char occurrences doesn't match for both, return false
        foreach(var c in charsToOccurrencesS.Keys)
        {
            if (!charsToOccurrencesT.ContainsKey(c)
                || charsToOccurrencesT[c] != charsToOccurrencesS[c])
            {
                return false;
            }
        }

        return true;
    }
}
