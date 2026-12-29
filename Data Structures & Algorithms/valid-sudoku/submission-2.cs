public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var rowSets = new HashSet<int>[board.Length];
        var colSets = new HashSet<int>[board.Length];
        for (int i = 0; i < board.Length; i += 3)
        {
            for (int j = 0; j < board.Length; j += 3)
            {
                

                var numberSet = new HashSet<int>();
                for (int n = 0; n < 3; n++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (rowSets[i + n] == null)
                        {
                            rowSets[i + n] = new HashSet<int>();
                        }
                        if (colSets[j + k] == null)
                        {
                            colSets[j + k] = new HashSet<int>();
                        }
                        if (Char.IsNumber(board[i + n][j + k]))
                        {
                            if (!rowSets[i + n].Add(board[i + n][j + k]))
                            {
                                return false;
                            }

                            if (!colSets[j + k].Add(board[i + n][j + k]))
                            {
                                return false;
                            }

                            if (!numberSet.Add(board[i + n][j + k] - '0'))
                            {
                                return false;
                            }
                        }
                    }
                }
            }
        }
        return true;
    }
}
