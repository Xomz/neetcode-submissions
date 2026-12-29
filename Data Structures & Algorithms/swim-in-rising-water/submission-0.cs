public class Solution {
    private int _M;
    private int _N;

    public int SwimInWater(int[][] grid) {
        // build adj list
        _M = grid.Length;
        _N = grid[0].Length;

        // path weight = max value square in path
        // min heap
        // [x, y, weight]
        var minHeap = new PriorityQueue<int[], int>();
        minHeap.Enqueue(new int[3] {0, 0, grid[0][0]}, grid[0][0]);

        var visitedSet = new HashSet<(int, int)>();
        while (minHeap.Count != 0)
        {
            var coordAndWeight = minHeap.Dequeue();
            var coordX = coordAndWeight[0];
            var coordY = coordAndWeight[1];
            var weight = coordAndWeight[2];

            if (visitedSet.Contains((coordX, coordY)))
            {
                continue;
            }

            if (coordX == _M - 1 && coordY == _N - 1)
            {
                return weight;
            }

            visitedSet.Add((coordX, coordY));
            // push surrounding coords to queue
            foreach ((var nuX, var nuY) in GetTraversableTilesFromCoordinate(coordX, coordY))
            {
                if (!visitedSet.Contains((nuX, nuY)))
                {
                    var nuWeight = Math.Max(weight, grid[nuX][nuY]);
                    minHeap.Enqueue(new int[3] {nuX, nuY, nuWeight}, nuWeight);
                }   
            }
        }

        return -1;
    }

    private List<(int, int)> GetTraversableTilesFromCoordinate(int x, int y)
    {
        var output = new List<(int, int)>();
        if (x > 0)
        {
            output.Add((x - 1, y));
        }
        if (x < _M - 1)
        {
            output.Add((x + 1, y));
        }
        if (y > 0)
        {
            output.Add((x, y - 1));
        }
        if (y < _N - 1)
        {
            output.Add((x, y + 1));
        }
        return output;
    }
}
