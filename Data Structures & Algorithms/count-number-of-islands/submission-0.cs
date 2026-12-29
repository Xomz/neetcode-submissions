public class Solution {
    public char[][] _Grid;
    public int _NumIslands;

    public int NumIslands(char[][] grid) {
        _Grid = grid;
        _NumIslands = 0;
        for (int i = 0; i < _Grid.Length; i++)
        {
            for (int j = 0; j < _Grid[0].Length; j++)
            {
                if (_Grid[i][j] == '1')
                {
                    _NumIslands++;
                    EraseIsland(i, j);
                }
            }
        }

        return _NumIslands;
    }

    public void EraseIsland(int i, int j)
    {
        // Check out of bounds
        if (i > _Grid.Length - 1 || i < 0 || j > _Grid[0].Length - 1 || j < 0)
        {
            return;
        }

        if (_Grid[i][j] == '0')
        {
            return;
        }

        _Grid[i][j] = '0';

        EraseIsland(i - 1, j);
        EraseIsland(i + 1, j);
        EraseIsland(i, j + 1);
        EraseIsland(i, j - 1);
    } 
}
