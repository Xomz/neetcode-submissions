public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var complementIndexDict = new Dictionary<int, int>();

        for(int i = 0; i < nums.Length; i++)
        {
            var complement = target - nums[i];
            if (complementIndexDict.ContainsKey(complement))
            {
                return [complementIndexDict[complement], i];
            }
            
            complementIndexDict[nums[i]] = i;
        }

        Console.WriteLine($"FUCK!!");
        return [0, 0];
    }
}
