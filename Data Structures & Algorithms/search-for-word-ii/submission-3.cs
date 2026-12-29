public class Solution {
    public char[][] _Board;

    public List<string> FindWords(char[][] board, string[] words) {
        _Board = board;

        var outputList = new List<string>();
        foreach(var word in words)
        {
            if (ShouldAddToOutputList(word))
            {
                outputList.Add(word);
            }
        }

        return outputList;
    }

    public bool ShouldAddToOutputList(string word)
    {
        for (int i = 0; i < _Board.Length; i++)
        {
            for (int j = 0; j < _Board[0].Length; j++)
            {
                if (Helper(word, i, j, 0))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public bool Helper(string word, int i, int j, int wordInd)
    {
        if (wordInd > word.Length - 1)
        {
            return true;
        }

        if (i > _Board.Length - 1 || i < 0 || j > _Board[0].Length - 1 || j < 0)
        {
            return false;
        }

        if (_Board[i][j] != word[wordInd])
        {
            return false;
        }

        // hit
        var charVal = _Board[i][j];
        _Board[i][j] = '#';
        wordInd++;
        if (Helper(word, i + 1, j, wordInd)
         || Helper(word, i - 1, j, wordInd)
         || Helper(word, i, j + 1, wordInd)
         || Helper(word, i, j - 1, wordInd))
        {
            _Board[i][j] = charVal;
            return true;
        }

        _Board[i][j] = charVal;
        return false;
    }
}
