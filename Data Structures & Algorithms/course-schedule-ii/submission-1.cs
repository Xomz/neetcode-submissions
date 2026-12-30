public class Solution {

    private List<int> _Output;

    public int[] FindOrder(int numCourses, int[][] prerequisites)
    {
        // adj list (sorted by class -> prereqs)
        var adjList = new Dictionary<int, List<int>>();
        var numPostreqs = new int[numCourses];
        for (int i = 0; i < numCourses; i++)
        {
            adjList[i] = new List<int>();
        }

        foreach (var prereqPair in prerequisites)
        {
            adjList[prereqPair[0]].Add(prereqPair[1]);
            numPostreqs[prereqPair[1]]++;
        }

        // find roots (classes w/ no prereqs)
        var roots = new List<int>();
        for (int i = 0; i < numCourses; i++)
        {
            if (numPostreqs[i] == 0)
            {
                roots.Add(i);
            }
        }

        // post order traversal 
        _Output = new List<int>();
        var visitedSet = new HashSet<int>();
        var path = new HashSet<int>();
        foreach (var root in roots)
        {
            if (!PostOrderTraversalFromNode(root,
                 visitedSet, path, adjList))
            {
                // cycle detected -> return []
                return new int[0];
            }
        }


        return _Output.ToArray();
    }


    private bool PostOrderTraversalFromNode(int i, 
        HashSet<int> visitedSet, HashSet<int> path,
        Dictionary<int, List<int>> adjList)
    {
        if (!path.Add(i)) // cycle detected
        {
            return false;
        }

        if (!visitedSet.Add(i)) // already evaluated
        {
            path.Remove(i);
            return true;
        }

        foreach (var preReq in adjList[i])
        {
            if (!PostOrderTraversalFromNode(preReq, visitedSet, path,
            adjList))
            {
                return false;
            }
        }

        path.Remove(i);
        _Output.Add(i);
        return true;
    }
}
