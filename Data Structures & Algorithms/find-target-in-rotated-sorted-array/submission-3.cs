public class Solution {
    public int Search(int[] nums, int target) {
        
        // find the pivot
        var i = 0;
        var j = nums.Length - 1;

        while (i < j)
        {
            var guessInd = (i + j) / 2;
            Console.WriteLine($"i = {i}, j = {j}, guessInd = {guessInd}");
            if (nums[guessInd] > nums[j])
            {
                // pivot is somewhere right
                i = guessInd + 1; 
            }
            else
            {
                // pivot is left
                j = guessInd - 1;
            }
        }

        // left side is sorted; right side is sorted
        // search left side for array, then right; if found in neither, return -1
        var result = BinarySearch(nums, target, i, nums.Length - 1);
        return result != -1 ? result : BinarySearch(nums, target, 0, j);
    }

    public int BinarySearch(int[] nums, int target, int i, int j)
    {
        while (i <= j)
        {
            var guessInd = (i + j) / 2;
            if (nums[guessInd] < target)
            {
                i = guessInd + 1;
            }
            else if (nums[guessInd] > target)
            {
                j = guessInd - 1;
            }
            else
            {
                return guessInd;
            }
        }

        return -1;
    }
}
