public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        
        var anagramMap = new Dictionary<string, List<string>>();
        for (int i = 0; i < strs.Length; i++)
        {
            var charArray = strs[i].ToCharArray();
            List<string> stringListInStrs; 
            Array.Sort(charArray);
            var sortedString = new String(charArray);
            if (anagramMap.TryGetValue(sortedString, out stringListInStrs))
            {
                stringListInStrs.Add(strs[i]);
            }
            else
            {
                anagramMap[sortedString] = new List<string> { strs[i] };
            }
        }

        var outputList = new List<List<string>>();
        foreach (var anagramKey in anagramMap.Keys)
        {
            outputList.Add(anagramMap[anagramKey]);
        }
        return outputList;
    }
}
