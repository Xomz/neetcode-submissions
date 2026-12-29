public class Solution {
    public string MinWindow(string s, string t) {
        var tFreqMap = new Dictionary<char, int>();
        var sFreqMap = new Dictionary<char, int>();
        foreach (var ch in t)
        {
            if (tFreqMap.ContainsKey(ch))
            {
                tFreqMap[ch] += 1;
            }
            else
            {
                tFreqMap[ch] = 1;
            }
        }

        var i = 0;
        var minSubstrInd = new int[] { -1, -1 };
        for(var j = 0; j < s.Length; j++)
        {
            if (tFreqMap.ContainsKey(s[j]))
            {
                if (sFreqMap.ContainsKey(s[j]))
                {
                    sFreqMap[s[j]] += 1;
                }
                else
                {
                    sFreqMap[s[j]] = 1;
                }
            }
            // while (!tFreqMap.ContainsKey(s[i]))
            // {
            //     if (sFreqMap.ContainsKey(s[i]))
            //     {
            //         sFreqMap[s[i]] -= 1;
            //     }
            //     i++;
            // }
            while (IsValidSubstring(sFreqMap, tFreqMap))
            {
                var substrLen = j - i + 1;
                if (minSubstrInd[0] == -1 || substrLen < (minSubstrInd[1] - minSubstrInd[0] + 1))
                {
                    minSubstrInd = new int[] { i, j };
                }
                if (sFreqMap.ContainsKey(s[i]))
                {
                    sFreqMap[s[i]] -= 1;
                }
                i++;
            }
        }

        if (minSubstrInd[0] == -1)
        {
            return "";
        }
        return s.Substring(minSubstrInd[0], (minSubstrInd[1] - minSubstrInd[0] + 1));
    }

    public bool IsValidSubstring(Dictionary<char, int> substringDict, Dictionary<char, int> tDict)
    {
        foreach (var key in tDict.Keys)
        {
            if (!substringDict.ContainsKey(key) || substringDict[key] < tDict[key])
            {
                return false;
            }
        }
        return true;
    }
}
