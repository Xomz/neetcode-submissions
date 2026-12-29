public class Solution {
    public int LongestConsecutive(int[] nums) {
        if (nums.Length == 0)
        {
            return 0;
        }

        var maxSequenceLength = 0;

        // convert array to hashset
        var numSet = new HashSet<int>(nums);

        // var numToOccurrences = new Dictionary<int, int>();
        // // count occurrences per number
        // foreach(var num in nums)
        // {
        //     if (numToOccurrences.ContainsKey(num))
        //     {
        //         numToOccurrences[num]++;
        //     }
        //     else
        //     {
        //         numToOccurrences[num] = 1;
        //     }
        // }

        foreach(var num in nums)
        {
            if (!numSet.Contains(num - 1)) // start of sequence
            {
                var sequenceLength = 0;
                var numInSequence = num;
                while (numSet.Contains(numInSequence))
                {
                    sequenceLength++;
                    numInSequence++;
                }
                
                maxSequenceLength = Math.Max(sequenceLength, maxSequenceLength);
            }
        }

        return maxSequenceLength;
    }
}
