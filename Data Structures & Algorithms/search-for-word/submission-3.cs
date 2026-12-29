public class Solution {
    char[][] _Board;
    string _Word;
    public bool Exist(char[][] board, string word) {
        _Board = board;
        _Word = word;

        for (int i = 0; i < board.Length; i++)
        {
            for (int j = 0; j < board[0].Length; j++)
            {
                if (Helper(i, j, 0))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool Helper(int i, int j, int wordInd)
    {
        Console.WriteLine($"i = {i}, j = {j}, wordInd = {wordInd}");
        if (wordInd > _Word.Length - 1)
        {
            // Console.WriteLine($"Alhamdulillah. i = {i}, j = {j}, wordInd = {wordInd}");
            return true;
        }

        if (i > _Board.Length - 1 || j > _Board[0].Length - 1)
        {
            return false;
        }

        if (i < 0 || j < 0)
        {
            return false;
        }
        
        if (_Board[i][j] != _Word[wordInd])
        {
            return false;
        }

        Console.WriteLine($"Match at [{i}, {j}]. wordInd = {wordInd}");
        wordInd++;
        var tempVal = _Board[i][j];
        _Board[i][j] = '#';
        
        var isAHit = Helper(i, j + 1, wordInd) 
            || Helper(i, j - 1, wordInd) 
            || Helper(i + 1, j, wordInd) 
            || Helper(i - 1, j, wordInd);
        
        if (!isAHit)
        {
            _Board[i][j] = tempVal;
        }

        return isAHit;
    }

    /*
        ABCE
        SFES
        ADEE
    */
}
