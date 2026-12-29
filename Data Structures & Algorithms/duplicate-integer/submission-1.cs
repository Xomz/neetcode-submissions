public class Solution {
    public bool hasDuplicate(int[] nums) {
        var numsMap = new HashSet<int>();
        foreach(var num in nums)
        {
            if (!numsMap.Add(num))
            {
                return true;
            }
        }

        return false;
    }
}