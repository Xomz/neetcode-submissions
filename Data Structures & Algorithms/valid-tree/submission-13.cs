public class Solution {
    private List<List<int>> _NodesToEdges;

    public bool ValidTree(int n, int[][] edges) {
        if (edges.Length == 0)
        {
            return n <= 1;
        }

        _NodesToEdges = new List<List<int>>();
        for (int i = 0; i < n; i++)
        {
            _NodesToEdges.Add(new List<int>());
        }

        // Get HashMap representation
        foreach(var edge in edges)
        {
            _NodesToEdges[edge[0]].Add(edge[1]);
            _NodesToEdges[edge[1]].Add(edge[0]);
        }
        var visited = new HashSet<int>();
        return IsValidTree(0, -1, visited) && visited.Count == n;
    }

    public bool IsValidTree(int currNode, int parentNode, HashSet<int> visited)
    {
        if (visited.Contains(currNode)) // cycle
        {
            return false;
        }

        visited.Add(currNode);
        foreach(var child in _NodesToEdges[currNode])
        {
            if (child == parentNode)
            {
                continue;
            }
            if (!IsValidTree(child, currNode, visited))
            {
                return false;
            }
        }

        return true;
    }
}
