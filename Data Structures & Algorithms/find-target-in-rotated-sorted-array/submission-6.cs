public class Solution {
    public int Search(int[] nums, int target) {
     // binary search for inflection point
     var i = 0;
     var j = nums.Length - 1;
     while (i < j && (j - i) > 1)
     {
        var guessInd = (j + i) / 2;
        if (nums[guessInd] < nums[j]) // inf. point before guessInd
        {
            j = guessInd;
        }
        else // inf. point after guessInd
        {
            i = guessInd;
        }
     }

     // identify start and end indices
     if (nums[i] < nums[j])
     {
        // array already in sorted order (edge case)
        return BinarySearch(nums, 0, nums.Length - 1, target);
     }
     
     var startInd =  target <= nums[nums.Length - 1] ? j : 0; 
     var endInd = target <= nums[nums.Length - 1] ? nums.Length - 1 : i;

     // binary search between points for target
     return BinarySearch(nums, startInd, endInd, target);
    }

    private int BinarySearch(int[] nums, int startInd, int endInd, int target)
    {
        // Console.WriteLine($"Searching between {startInd} and {endInd}");
        while (startInd <= endInd)
        {
            var guessInd = (endInd + startInd) / 2;
            if (target < nums[guessInd])
            {
                endInd = guessInd - 1;
            }
            else if (target > nums[guessInd])
            {
                startInd = guessInd + 1;
            }
            else
            {
                return guessInd;
            }
        }

        return -1;
    }

}
