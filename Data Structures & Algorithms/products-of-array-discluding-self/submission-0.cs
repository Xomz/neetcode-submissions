public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
       var prefixArray = new int[nums.Length];
       var suffixArray = new int[nums.Length];
       var outputArray = new int[nums.Length];

       prefixArray[0] = 1;
       suffixArray[nums.Length - 1] = 1;
       for (int i = 1; i < nums.Length; i++)
       {
            prefixArray[i] = prefixArray[i - 1] * nums[i - 1];
       }

       for (int i = nums.Length - 2; i > -1; i--)
       {
            suffixArray[i] = suffixArray[i + 1] * nums[i + 1];
       }

       for (int i = 0; i < nums.Length; i++)
       {
            outputArray[i] = prefixArray[i] * suffixArray[i];
       }

       return outputArray;
    }
}
