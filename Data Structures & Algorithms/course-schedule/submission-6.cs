public class Solution {
    public Dictionary<int, HashSet<int>> _CoursesToPrereqs; 
    public bool CanFinish(int numCourses, int[][] prerequisites) {
        var uniqueCourses = new HashSet<int>();
        var prereqStack = new Stack<int>();

        // Get courses to prereqs for easy lookup
        _CoursesToPrereqs = new Dictionary<int, HashSet<int>>();
        foreach(var course in prerequisites)
        {
            if (!_CoursesToPrereqs.ContainsKey(course[0]))
            {
                _CoursesToPrereqs[course[0]] = new HashSet<int>();
            }
            for (int j = 1; j < course.Length; j++)
            {
                uniqueCourses.Add(course[j]);
                _CoursesToPrereqs[course[0]].Add(course[j]);
            }
        }

        foreach(var key in _CoursesToPrereqs.Keys)
        {
            if (ContainsCycle(key, new HashSet<int>()))
            {
                Console.WriteLine($"Cycle detected for course {key}");
                return false;
            }
        }

        Console.WriteLine($"uniqueCourses.Count = {uniqueCourses.Count}");
        return uniqueCourses.Count <= numCourses;
    }

    public bool ContainsCycle(int courseNum, HashSet<int> visitedNodes)
    {
        Console.Write($"courseNum: {courseNum}. visitedNodes: [");
        foreach(var node in visitedNodes)
        {
            Console.Write($"{node},");
        }
        Console.WriteLine("]");
        if (visitedNodes.Contains(courseNum))
        {
            return true;
        }
        if (!_CoursesToPrereqs.ContainsKey(courseNum))
        {
            return false;
        }
        if (_CoursesToPrereqs[courseNum].Count == 0)
        {
            return false;
        }

        visitedNodes.Add(courseNum);
        foreach(var prereqNum in _CoursesToPrereqs[courseNum])
        {
            if (ContainsCycle(prereqNum, visitedNodes))
            {
                return true;
            }
            visitedNodes.Remove(prereqNum);
        }
        return false;
    }
}
