public class Solution {
    public int FindMin(int[] nums) {
        // binary search for array wrap point
        var i = 0;
        var j = nums.Length - 1;
        while (i < j && (j - i) > 1)
        {
            var guessInd = (j + i) / 2;
            if (nums[guessInd] > nums[j]) // array wraps b/n guessInd and j
            {
                i = guessInd;
            }
            else // array wraps b/n guessInd and i
            {
                j = guessInd;
            }
        }

        return Math.Min(nums[i], nums[j]);
    }
}
