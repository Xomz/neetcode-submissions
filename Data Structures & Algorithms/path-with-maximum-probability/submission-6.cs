public class Solution {
    public double MaxProbability(int n, int[][] edges, double[] succProb, int start_node, int end_node) {
        // create adjacency list
        var adjList = new Dictionary<int, List<(int, double)>>();
        for (int i = 0; i < edges.Length; i++)
        {
            if (!adjList.ContainsKey(edges[i][0]))
            {
                adjList[edges[i][0]] = new List<(int, double)>();
            }
            if (!adjList.ContainsKey(edges[i][1]))
            {
                adjList[edges[i][1]] = new List<(int, double)>();
            }

            adjList[edges[i][0]].Add((edges[i][1], succProb[i]));
            adjList[edges[i][1]].Add((edges[i][0], succProb[i]));

            // src -> (dst, prob)
        }

        // max heap
        var comparator = Comparer<double>.Create((x,y) => y.CompareTo(x));
        var maxHeap = new PriorityQueue<(int, double), double>(comparator);
        var visitedSet = new HashSet<int>();

        maxHeap.Enqueue((start_node, 1.0), 1.0);
        while (maxHeap.Count != 0)
        {
            (var dstNode, var probability) = maxHeap.Dequeue();
            
            if (visitedSet.Contains(dstNode))
            {
                continue;
            }

            if (dstNode == end_node)
            {
                return probability;
            } 

            visitedSet.Add(dstNode);

            if (!adjList.ContainsKey(dstNode))
            {
                continue;
            }

            foreach((var thirdNode, var thirdNodeProbability) in adjList[dstNode])
            {
                if (!visitedSet.Contains(thirdNode))
                {
                    var nuProb = probability * thirdNodeProbability;
                maxHeap.Enqueue((thirdNode, nuProb), nuProb);
                }
            }
        }

        // return max probability
        return 0.0;
    }
}