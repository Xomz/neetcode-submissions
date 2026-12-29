public class PrefixTree {
    TrieNode _Head;

    public PrefixTree() {
        _Head = new TrieNode();    
    }
    
    public void Insert(string word) {
        var currNode = _Head;
        foreach (var ch in word)
        {
            if (!currNode.Children.ContainsKey(ch))
            {
                currNode.Children[ch] = new TrieNode();
            }
            currNode = currNode.Children[ch];
        }

        currNode.IsEndOfWord = true;
    }
    
    public bool Search(string word) 
    {
        var currNode = _Head;
        foreach (var ch in word)
        {
            if (!currNode.Children.ContainsKey(ch))
            {
                return false;
            }

            currNode = currNode.Children[ch];
        }
        return currNode.IsEndOfWord;
    }
    
    public bool StartsWith(string prefix) 
    {
        var currNode = _Head;
        foreach (var ch in prefix)
        {
            if (!currNode.Children.ContainsKey(ch))
            {
                return false;
            }

            currNode = currNode.Children[ch];
        }
        return true;
    }
}

public class TrieNode
{
    public Dictionary<char, TrieNode> Children;
    
    public bool IsEndOfWord;

    public char Value;

    public TrieNode()
    {
        Children = new Dictionary<char, TrieNode>();
        IsEndOfWord = false;
    }
}
