public class WordDictionary {

    public TrieNode _Root;

    public WordDictionary() {
        _Root = new TrieNode();
    }
    
    public void AddWord(string word) {
        var currNode = _Root;
        foreach(var ch in word)
        {
            if (!currNode.Children.ContainsKey(ch))
            {
                currNode.Children[ch] = new TrieNode();
            }
            currNode = currNode.Children[ch];
        }

        currNode.IsEndOfWord = true;
    }
    
    public bool Search(string word) {
        return SearchHelper(_Root, word, 0);
    }

    public bool SearchHelper(TrieNode node, string word, int wordInd)
    {
        if (wordInd > word.Length - 1)
        {
            return node.IsEndOfWord;
        }
        
        if (node.Children.ContainsKey(word[wordInd]))
        {
            return SearchHelper(node.Children[word[wordInd]], word, wordInd + 1);
        }

        if (word[wordInd] == '.')
        {
            foreach(var child in node.Children.Keys)
            {
                var currNode = node.Children[child];

                if (SearchHelper(currNode, word, wordInd + 1))
                {
                    return true;
                }
            }
        }

        return false;
    }
}

public class TrieNode {
    
    public Dictionary<char, TrieNode> Children;

    public bool IsEndOfWord; 

    public TrieNode()
    {
        Children = new Dictionary<char, TrieNode>();
        IsEndOfWord = false;
    }
}
