public class Solution {
    public Dictionary<int, HashSet<int>> _CoursesToPrereqs; 
    public HashSet<int> _SafeCourses;
    public bool CanFinish(int numCourses, int[][] prerequisites) {
        var uniqueCourses = new HashSet<int>();

        // Get courses to prereqs for easy lookup
        _CoursesToPrereqs = new Dictionary<int, HashSet<int>>();
        _SafeCourses = new HashSet<int>();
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
                return false;
            }
            _SafeCourses.Add(key);
        }

        return uniqueCourses.Count <= numCourses;
    }

    public bool ContainsCycle(int courseNum, HashSet<int> visitedNodes)
    {
        if (visitedNodes.Contains(courseNum))
        {
            return true;
        }
        if (_SafeCourses.Contains(courseNum))
        {
            return false;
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
