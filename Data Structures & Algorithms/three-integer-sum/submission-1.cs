public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);
        var addedSublistStrings = new HashSet<string>();
        var outputList = new HashSet<List<int>>();
        
        for (int i = 0; i < nums.Length - 2; i++)
        {
            var j = i + 1;
            var k = nums.Length - 1;
            var desiredSum = -1 * nums[i];
            while (j < k)
            {
                var currSum = nums[j] + nums[k];
                if (currSum > desiredSum)
                {
                    k--;
                }
                if (currSum < desiredSum)
                {
                    j++;
                }
                if (currSum == (-1 * nums[i]))
                {
                    if (addedSublistStrings.Add($"{nums[i]}{nums[j]}{nums[k]}"))
                    {
                        outputList.Add(new List<int> { nums[i], nums[j], nums[k] });
                    }
                    j++;
                }
            }
        }

        return outputList.ToList();
    }
}
