public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var numsMap = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            int index;
            var difference = target - nums[i];
            if (numsMap.TryGetValue(difference, out index))
            {
                return new int[] { index, i };
            }
            else
            {
                numsMap[nums[i]] = i;
            }
        }

        return new int[] {0, 0};
    }
}
