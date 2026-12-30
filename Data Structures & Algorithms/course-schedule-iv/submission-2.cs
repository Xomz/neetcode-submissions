public class Solution {
    public List<bool> CheckIfPrerequisite(int numCourses, int[][] prerequisites, int[][] queries) 
    {
        // build adj list
        var adjList = new List<int>[numCourses];
        for (int i = 0; i < numCourses; i++)
        {
            adjList[i] = new List<int>();
        }
        var numPrereqs = new int[numCourses];
        foreach (var prereqPair in prerequisites)
        {
            adjList[prereqPair[0]].Add(prereqPair[1]); // prereq -> postreq
            numPrereqs[prereqPair[1]]++;
        }
        
        // identify roots (classes w/ no prereqs)
        var roots = new List<int>();
        Console.Write("roots: ");
        for (int i = 0; i < numCourses; i++)
        {
            if (numPrereqs[i] == 0)
            {
                roots.Add(i);
                Console.Write($"{i},");
            }
        }
        Console.WriteLine();

        // post-order traversal from roots; build map of node -> path set
        var classToPrereqs = new HashSet<int>[numCourses];
        for (int i = 0; i < numCourses; i++)
        {
            classToPrereqs[i] = new HashSet<int>();
        }

        var visitedSet = new HashSet<int>();
        var path = new HashSet<int>();
        foreach (var root in roots)
        {
            TraverseGraphFromRootNode(root, -1, classToPrereqs, visitedSet, path, adjList);
        }

        // determine if v_j in query had u_j in its path
        var output = new List<bool>();
        foreach (var query in queries)
        {
            output.Add(classToPrereqs[query[1]].Contains(query[0]));
        }

        // debug

        for(int i = 0; i < numCourses; i++)
        {
            Console.Write($"{i} -> [");
            foreach (var course in classToPrereqs[i])
            {
                Console.Write($"{course},");
            }
            Console.WriteLine("]");
        }
        return output;
    }

    private void TraverseGraphFromRootNode(int node, int prevNode,
     HashSet<int>[] classToPrereqs, HashSet<int> visitedSet,
     HashSet<int> path, List<int>[] adjList)
     {
        int prevCount = classToPrereqs[node].Count;
        classToPrereqs[node].UnionWith(path);

        if (visitedSet.Contains(node) && classToPrereqs[node].Count == prevCount)
        {
            return;
        }
        visitedSet.Add(node);

        path.Add(node);

        foreach (var neighbor in adjList[node])
        {
            TraverseGraphFromRootNode(neighbor, node, classToPrereqs, visitedSet, path, adjList);
        }

        path.Remove(node);
     }
}