public class Solution {
    public string foreignDictionary(string[] words) {
        if (words.Length == 1)
        {
            var returnString = "" + words[0][0];
            foreach (var character in words[0])
            {
                if (returnString[returnString.Length - 1] != character)
                {
                    returnString += character;
                }
            }
            return returnString;
        }
        
        // build adj list
        var adjList = ParseAdjacencyListFromWordList(words);

        if (adjList == null)
        {
            return "";
        }
        
       // topo sort from root node (first letter in word array?) 
       var output = new List<char>();
       var visitedSet = new HashSet<char>();
       var path = new HashSet<char>();
       
       foreach (var character in adjList.Keys)
       {
            if (!DFS(character, adjList, visitedSet, path, output))
            {
                return "";
            }
       }

        output.Reverse();

        var dictionaryString = "";
        foreach(var dictChar in output)
        {
            dictionaryString += dictChar;
        }

        return dictionaryString;       
    }

    private Dictionary<char, HashSet<char>> ParseAdjacencyListFromWordList(string[] words)
    {
        // build adj list keys
        var adjList = new Dictionary<char, HashSet<char>>();
        foreach(var word in words)
        {
            for (int i = 0; i < word.Length; i++)
            {
                if(!adjList.ContainsKey(word[i]))
                {
                    adjList[word[i]] = new HashSet<char>();
                }
            }
        }

        // find the first point at which two words diverge
        for (int i = 1; i < words.Length; i++)
        {
            var wordOne = words[i - 1];
            var wordTwo = words[i];

            if (wordOne == wordTwo)
            {
                continue;
            }

            var charPointer = 0;
            while (charPointer < Math.Min(wordOne.Length, wordTwo.Length)
                && wordOne[charPointer] == wordTwo[charPointer])
            {
                charPointer++;
            }

            // check for invalid prefix placement
            if (charPointer >= Math.Min(wordOne.Length, wordTwo.Length)
                && wordOne.Length > wordTwo.Length)
            {
                return null;   
            }

            // mark letter1 -> letter2 unles they're equal
            var letterOne = wordOne[Math.Min(wordOne.Length - 1, charPointer)];
            var letterTwo = wordTwo[Math.Min(wordOne.Length - 1, charPointer)];

            if (letterOne != letterTwo)
            {
                adjList[letterOne].Add(letterTwo);
            }
        }

        return adjList;
    }

    private bool DFS(char currChar, Dictionary<char, HashSet<char>> adjList,
        HashSet<char> visitedSet, HashSet<char> path, List<char> output)
    {
        if (!path.Add(currChar)) // cycle detected
        {
            return false;
        }

        if (!visitedSet.Add(currChar))
        {
            path.Remove(currChar);
            return true;
        }

        foreach (var child in adjList[currChar])
        {
            if (!DFS(child, adjList, visitedSet, path, output))
            {
                return false;
            }
        }

        path.Remove(currChar);
        output.Add(currChar);

        return true;
    }
}
