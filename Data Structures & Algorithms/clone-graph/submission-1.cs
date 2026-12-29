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

    public Dictionary<int, Node> _ValsToNodes;
    public Node CloneGraph(Node node) {
        if (node == null)
        {
            return node;
        }
        var nodeQ = new Queue<(Node, Node)>();
        _ValsToNodes = new Dictionary<int, Node>();
        var copyHead = CloneNode(node);
        nodeQ.Enqueue((node, copyHead));
        var processedNodeVals = new HashSet<int>();

        while (nodeQ.Count != 0)
        {
            var (currNode, copiedNode) = nodeQ.Dequeue();

            var copiedNeighbors = new List<Node>();
            foreach(var neighbor in currNode.neighbors)
            {
                var nuNeighbor = CloneNode(neighbor);
                copiedNeighbors.Add(nuNeighbor);

                if (!processedNodeVals.Contains(neighbor.val))
                {
                    nodeQ.Enqueue((neighbor, nuNeighbor));
                }
            }
            
            copiedNode.neighbors = copiedNeighbors;
            processedNodeVals.Add(currNode.val);
            _ValsToNodes[copiedNode.val] = copiedNode;
        }

        return copyHead;
    }

    public Node CloneNode(Node node)
    {
        if (_ValsToNodes.ContainsKey(node.val))
        {
            return _ValsToNodes[node.val];
        }

        var nuNode = new Node();
        nuNode.val = node.val;
        return nuNode;
    }
}
