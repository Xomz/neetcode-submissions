public class Solution {
    private Dictionary<int, HashSet<int>> _NodesToEdges;
    private HashSet<int> _TraversedNodes;

    public bool ValidTree(int n, int[][] edges) {
        if (edges.Length == 0)
        {
            return n <= 1;
        }

        _NodesToEdges = new Dictionary<int, HashSet<int>>();
        _TraversedNodes = new HashSet<int>();

        // Get HashMap representation
        foreach(var edge in edges)
        {
            if (!_NodesToEdges.ContainsKey(edge[0]))
            {
                _NodesToEdges[edge[0]] = new HashSet<int>();
            }
            _NodesToEdges[edge[0]].Add(edge[1]);

            if (!_NodesToEdges.ContainsKey(edge[1]))
            {
                _NodesToEdges[edge[1]] = new HashSet<int>();
            }

            _NodesToEdges[edge[1]].Add(edge[0]);
        }
        var root = edges[0][0];
        return IsValidTree(edges[0][0], -1) && _TraversedNodes.Count == n;
    }

    public bool IsValidTree(int currNode, int parentNode)
    {
        if (_TraversedNodes.Contains(currNode)) // cycle
        {
            return false;
        }
        _TraversedNodes.Add(currNode);

        foreach(var child in _NodesToEdges[currNode])
        {
            if (child == parentNode)
            {
                continue;
            }
            if (!IsValidTree(child, currNode))
            {
                return false;
            }
        }

        return true;
    }
}
