public class Solution {
    private int _OutputPointer;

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
        var output = new int[numCourses];
        _OutputPointer = 0;

        var visitedSet = new HashSet<int>();
        var path = new HashSet<int>();
        foreach (var root in roots)
        {
            if (!PostOrderTraversalFromNode(root,
                 visitedSet, path, adjList, output))
            {
                // cycle detected -> return []
                return new int[0];
            }
        }


        return roots.Count > 0 ? output : new int[0];
    }


    private bool PostOrderTraversalFromNode(int i, 
        HashSet<int> visitedSet, HashSet<int> path,
        Dictionary<int, List<int>> adjList, int[] output)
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
            adjList, output))
            {
                return false;
            }
        }

        path.Remove(i);
        output[_OutputPointer++] = i;
        return true;
    }
}
