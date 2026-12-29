class Solution {
    public int[] twoSum(int[] nums, int target) {
        Map<Integer, Integer> numToInd = new HashMap<Integer, Integer>();
        for (int i = 0; i < nums.length; i++)
        {
            numToInd.put(nums[i], i);
        }

        for(int i = 0; i < nums.length; i++)
        {
            int complement = target - nums[i];
            if (numToInd.containsKey(complement))
            {
                Integer ind = numToInd.get(complement);
                if (ind != i)
                {
                    return new int[] { i, ind };
                }
            }
        }

        return new int[] {0, 0};
    }
}
