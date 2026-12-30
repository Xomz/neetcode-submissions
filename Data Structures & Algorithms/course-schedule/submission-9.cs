public class Solution {
    public bool CanFinish(int numCourses, int[][] prerequisites) {
        // build adj list
        var adjList = new Dictionary<int, List<int>>();
        for (int i = 0; i < numCourses; i++)
        {
            adjList[i] = new List<int>();
        }

        foreach (var prereqPair in prerequisites)
        {
            var prereq = prereqPair[1];
            var postReq = prereqPair[0];
            adjList[prereq].Add(postReq);
        }

        // can we traverse all nodes in the graph without cycling? 
        var visitedSet = new HashSet<int>();
        for (int i = 0; i < numCourses; i++)
        {
            if (DoesSubgraphContainCycles(i, 
                adjList, new HashSet<int>(), visitedSet))
            {
                return false;
            }
        }

        return true;
    }

    private bool DoesSubgraphContainCycles(
        int nodeNum, Dictionary<int, List<int>> adjList, 
        HashSet<int> path, HashSet<int> visitedSet)
    {
        if (!path.Add(nodeNum)) // cycle detected
        {
            return true;
        }

        if (!visitedSet.Add(nodeNum)) // already assessed node
        {
            path.Remove(nodeNum);
            return false;
        }

        foreach(var neighborNodeNum in adjList[nodeNum])
        {
            if (DoesSubgraphContainCycles(neighborNodeNum,
                adjList, path, visitedSet))
            {
                return true;
            }
        }

        path.Remove(nodeNum);
        return false;
    }
}
