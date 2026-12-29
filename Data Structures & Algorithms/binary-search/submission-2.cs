public class Solution {
    public int Search(int[] nums, int target) {
        var i = 0;
        var j = nums.Length - 1;

        while (j - i > 1)
        {
            var checkedIndex = (j + i) / 2;
            if (target < nums[checkedIndex])
            {
                j = checkedIndex;
            }
            else if (target > nums[checkedIndex])
            {
                i = checkedIndex;
            }
            else
            {
                return checkedIndex;
            }
        }

        if (nums[i] == target)
        {
            return i;
        }

        if (nums[j] == target)
        {
            return j;
        }

        return -1;
    }
}
