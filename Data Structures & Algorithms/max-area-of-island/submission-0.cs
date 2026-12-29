public class Solution {
    private int[][] _Grid;
    private int _M;
    private int _N;

    public int MaxAreaOfIsland(int[][] grid) {
        _Grid = grid;
        _M = grid.Length;
        _N = grid[0].Length;

        var maxArea = 0;

        for (int i = 0; i < _M; i++)
        {
            for (int j = 0; j < _N; j++)
            {
                if (_Grid[i][j] == 1)
                {
                   maxArea = Math.Max(maxArea, FindIslandArea(i, j)); 
                }
            }
        }

        return maxArea;
    }

    private int FindIslandArea(int i, int j)
    {
        if (i < 0 || i >= _M)
        {
            return 0;
        }

        if (j < 0 || j >= _N)
        {
            return 0;
        }

        if (_Grid[i][j] == 0)
        {
            return 0;
        }

        _Grid[i][j] = 0;

        return 1 + FindIslandArea(i + 1, j)
                 + FindIslandArea(i - 1, j)
                 + FindIslandArea(i, j + 1)
                 + FindIslandArea(i, j - 1);
    }
}
