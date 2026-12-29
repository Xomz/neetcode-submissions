public class Solution {
    public int CharacterReplacement(string s, int k) {
        if (s.Length <= k)
        {
            return s.Length;
        }

        var charToOccurrencesDict = new Dictionary<char, int>();
        charToOccurrencesDict[s[0]] = 1;
        var maxChar = s[0];
        var maxSubstrLength = 1;

        var i = 0;
        var j = 1;

        while (j < s.Length)
        {
            var substrLength = j - i + 1;
            if (charToOccurrencesDict.ContainsKey(s[j]))
            {
                charToOccurrencesDict[s[j]]++; 
            }
            else
            {
                charToOccurrencesDict[s[j]] = 1;
            }
            maxChar = GetMaxCharFromDict(charToOccurrencesDict);

            if (substrLength - charToOccurrencesDict[maxChar] > k)
            {
                // no room for replacement; need to shrink substring
                charToOccurrencesDict[s[i]]--;
                maxChar = GetMaxCharFromDict(charToOccurrencesDict);

                i++;
            }
            else
            {
                // no swap needed or room for swap; valid substring
                maxSubstrLength = Math.Max(substrLength, maxSubstrLength);
            }
            j++;
        }

        return maxSubstrLength;
    }

    private char GetMaxCharFromDict(Dictionary<char, int> charToOccurrencesDict)
    {
        var maxOccurrences = 0;
        var maxChar = 'a';
        foreach (var key in charToOccurrencesDict.Keys)
        {
            if (charToOccurrencesDict[key] > maxOccurrences)
            {
                maxChar = key;
                maxOccurrences = charToOccurrencesDict[key];
            }
        }

        return maxChar;
    }
}
