public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        var i = 0;
        var output = new List<List<int>>();

        Array.Sort(nums);
        
        while (i < nums.Length - 2 && nums[i] <= 0)
        {
            if (i > 0 && nums[i] == nums[i - 1])
            {
                i++;
                continue; 
            }
            
            var j = i + 1;
            var k = nums.Length - 1;

            while (j < k)
            {
                var currSum = nums[i] + nums[j] + nums[k];
                if (currSum < 0)
                {
                    do
                    {
                        j++;
                    } while (j < k && nums[j] == nums[j - 1]);
                }
                else if (currSum > 0)
                {
                    do
                    {
                        k--;
                    } while (j < k && nums[k] == nums[k + 1]);
                }
                else
                {
                    output.Add(new List<int> {nums[i], nums[j], nums[k]});
                    do
                    {
                        j++;
                    } while (j < k && nums[j] == nums[j - 1]);
                }
            }
            i++;
        }

        return output;
    }
}
