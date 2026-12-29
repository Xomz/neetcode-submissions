public class Solution {
    public int NetworkDelayTime(int[][] times, int n, int k) {
        var longestTime = -1;

        // create adjacency list
        var adjList = new Dictionary<int, List<(int, int)>>();
        foreach (var edge in times)
        {
            if (!adjList.ContainsKey(edge[0]))
            {
                adjList[edge[0]] = new List<(int, int)>();
            }

            if (!adjList.ContainsKey(edge[1]))
            {
                adjList[edge[1]] = new List<(int, int)>();
            }

            adjList[edge[0]].Add((edge[1], edge[2]));
        }
        
        if (!adjList.ContainsKey(k))
        {
            return -1;
        }

        // add source node to min heap
        var minHeap = new PriorityQueue<(int, int), int>();
        minHeap.Enqueue((k, 0), 0);

        var nodesToDelayTime = new Dictionary<int, int>();
        var visitedSet = new HashSet<int>();

        while (minHeap.Count > 0)
        {
            (var dstNode, var dstWeight) = minHeap.Dequeue();

            if (nodesToDelayTime.ContainsKey(dstNode))
            {
                continue;
            }

            nodesToDelayTime[dstNode] = dstWeight;
            visitedSet.Add(dstNode);
            longestTime = Math.Max(longestTime, dstWeight);

            foreach((var thirdNode, var thirdWeight) in adjList[dstNode])
            {
                minHeap.Enqueue((thirdNode, dstWeight + thirdWeight), dstWeight + thirdWeight);
            }
        }

        return visitedSet.Count == n ? longestTime : -1;
    }
}
