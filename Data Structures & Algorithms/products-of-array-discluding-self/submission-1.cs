public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var prefixArray = new int[nums.Length];
        var suffixArray = new int[nums.Length];
        var outputArray = new int[nums.Length];


        // build prefix array
        prefixArray[0] = 1;
        // [1, 0, 0, 0]
        // [1, 1, 0, 0]
        // [1, 1, 2, 0]
        // [1, 1, 2, 8]

        for (int i = 1; i < nums.Length; i++)
        {
            prefixArray[i] = prefixArray [i - 1] * nums[i - 1];
        }

        // build suffix array
        // [0, 0, 0, 1]
        // [0, 0, 6, 1]
        // [0, 24, 6, 1]
        // [48, 24, 6, 1]
        suffixArray[nums.Length - 1] = 1;
        for (int i = nums.Length - 2; i >= 0; i--)
        {
            suffixArray[i] = suffixArray [i + 1] * nums[i + 1];
        }

        // build output array
        for(int i = 0; i < outputArray.Length; i++)
        {
            outputArray[i] = prefixArray[i] * suffixArray[i];
        }

        return outputArray;
    }
}
