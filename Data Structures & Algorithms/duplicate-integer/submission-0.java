class Solution {
    public boolean hasDuplicate(int[] nums) {
        HashSet<Integer> numSet = new HashSet<Integer>();
        for(int num : nums)
        {
            if (numSet.contains(Integer.valueOf(num)))
            {
                return true;
            }
            numSet.add(Integer.valueOf(num));
        }

        return false;
    }
}