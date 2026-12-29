public class Solution {
    public int LongestConsecutive(int[] nums) { 
        if (nums.Length == 1 || nums.Length == 0)
        {
            return nums.Length;
        }

        var numsSet = new HashSet<int>(nums);
        var newNums = new int[numsSet.Count];
        numsSet.CopyTo(newNums);
        Array.Sort(newNums);

        foreach (var num in newNums)
        {
            Console.Write($"{num},");
        }

        var longestSequence = 1;
        var currSequence = 1; 
        for (int i = 1; i < newNums.Length; i++)
        {
            var diff = newNums[i] - newNums[i - 1];
            if (diff == 1)
            {
                currSequence++;
                if (longestSequence < currSequence)
                {
                    longestSequence = currSequence;

                }
            }
            else
            {
                currSequence = 1;
            }
        }

        return longestSequence;
    }
}
