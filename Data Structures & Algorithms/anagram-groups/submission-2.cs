public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var sortedStrToOccurrences = new Dictionary<string, List<string>>();

        foreach (var str in strs) // n
        {
            var sortedCharArray = str.ToCharArray();
            Array.Sort(sortedCharArray); // mlogm
            var sortedStr = new string(sortedCharArray); // m

            if (!sortedStrToOccurrences.ContainsKey(sortedStr))
            {
                sortedStrToOccurrences[sortedStr] = new List<string>() { str };
            }
            else
            {
                sortedStrToOccurrences[sortedStr].Add(str);
            }
        }

        var output = new List<List<string>>();
        foreach(var key in sortedStrToOccurrences.Keys) // n
        {
            output.Add(sortedStrToOccurrences[key]);
        }

        return output;
    }
}
