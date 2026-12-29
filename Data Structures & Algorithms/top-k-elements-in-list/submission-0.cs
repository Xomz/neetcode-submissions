public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var numsToFreq = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            int freq;
            if (numsToFreq.TryGetValue(num, out freq))
            {
                numsToFreq[num] = freq + 1;
            }
            else
            {
                numsToFreq[num] = 0;
            }
        }

        var queue = new PriorityQueue<int, int>(Comparer<int>.Create((x, y) => y.CompareTo(x)));
        foreach (var key in numsToFreq.Keys)
        {
            queue.Enqueue(key, numsToFreq[key]);
        }

        var output = new int[k];
        for (int i = 0; i < k; i++)
        {
            output[i] = queue.Dequeue();
        }
        return output;
    }
}
