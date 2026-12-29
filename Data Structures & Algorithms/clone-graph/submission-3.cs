/*
// Definition for a Node.
public class Node {
    public int val;
    public IList<Node> neighbors;

    public Node() {
        val = 0;
        neighbors = new List<Node>();
    }

    public Node(int _val) {
        val = _val;
        neighbors = new List<Node>();
    }

    public Node(int _val, List<Node> _neighbors) {
        val = _val;
        neighbors = _neighbors;
    }
}
*/

public class Solution {
    public Node CloneGraph(Node node) {
        if (node == null) return null;

        var nodeQ = new Queue<Node>();
        var nodeToClone = new Dictionary<Node, Node>();

        nodeQ.Enqueue(node);

        while (nodeQ.Count != 0)
        {
            var originalNode = nodeQ.Dequeue();
            if (!nodeToClone.ContainsKey(originalNode))
            {
                nodeToClone[originalNode] = new Node(originalNode.val);
            }
            var cloneNode = nodeToClone[originalNode];

            foreach(var neighbor in originalNode.neighbors)
            {
                if (nodeToClone.ContainsKey(neighbor))
                {
                    cloneNode.neighbors.Add(nodeToClone[neighbor]);
                }
                else
                {
                    var clonedNeighbor = new Node(neighbor.val);
                    nodeToClone[neighbor] = clonedNeighbor;
                    cloneNode.neighbors.Add(clonedNeighbor);
                    nodeQ.Enqueue(neighbor);
                }
            }
        }

        return nodeToClone[node];
    }
}
