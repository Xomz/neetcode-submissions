public class Solution {
    public int FindMin(int[] nums) {
        // binary search for number
        var minVal = int.MaxValue;
        var i = 0;
        var j = nums.Length - 1;
        while ((j - i) > 1)
        {
            var guessInd = (i + j) / 2;
            if (nums[guessInd] < nums[i])
            {
                j = guessInd;
            }
            else
            {
                i = guessInd;
            }
        }
        
        if (nums[j] > nums[i])
        {
            return nums[0];
        }
        
        return Math.Min(nums[i], nums[j]);
    }
}
