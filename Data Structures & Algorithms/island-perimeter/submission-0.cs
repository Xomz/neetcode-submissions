public class Solution {

    private int[][] _Grid;
    private int _M;
    private int _N;

    public int IslandPerimeter(int[][] grid) {
        var perimeter = 0;
        _M = grid.Length;
        _N = grid[0].Length;
        _Grid = grid;

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[0].Length; j++)
            {
                perimeter += CalculatePerimeterContribution(i, j);
            }
        }

        return perimeter;
    }

    private int CalculatePerimeterContribution (int i, int j)
    {
        if (_Grid[i][j] == 0)
        {
            return 0;
        }

        var contribution = 0;
        if (i - 1 < 0 || _Grid[i - 1][j] == 0)
        {
            contribution += 1;
        }

        if (i + 1 >= _M || _Grid[i + 1][j] == 0)
        {
            contribution += 1;
        }

        if (j - 1 < 0 || _Grid[i][j - 1] == 0)
        {
            contribution += 1;
        }

        if (j + 1 >= _N || _Grid[i][j + 1] == 0)
        {
            contribution += 1;
        }

        return contribution;
    }
}