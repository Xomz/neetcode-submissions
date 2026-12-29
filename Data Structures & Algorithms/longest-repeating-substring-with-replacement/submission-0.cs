public class Solution {
    public int CharacterReplacement(string s, int k) {
        var longestLength = 0;
        var charFreqMap = new Dictionary<char, int>();
        var i = 0;
        for (int j = 0; j < s.Length; j++)
        {
            var substrLength = j - i + 1;

            if (!charFreqMap.ContainsKey(s[j]))
            {
                charFreqMap[s[j]] = 1;
            }
            else
            {
                charFreqMap[s[j]] += 1;
            }

            while (k < substrLength - GetMaxValInDict(charFreqMap))
            {
                charFreqMap[s[i]] -= 1;
                i++;
                substrLength--;
            }
            
            if (substrLength > longestLength)
            {
                longestLength = substrLength;
            }
        }

        return longestLength;
    }

    public int GetMaxValInDict(Dictionary<char, int> dict)
    {
        var maxVal = 0;
        foreach (var key in dict.Keys)
        {
            if (dict[key] > maxVal)
            {
                maxVal = dict[key];
            }
        }
        return maxVal;
    }
}
