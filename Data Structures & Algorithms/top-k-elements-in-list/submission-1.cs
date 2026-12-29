public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        // build dictionary with numOccurrences (n)
        var numToOccurrences = new Dictionary<int, int>();

        foreach(var num in nums)
        {
            if(numToOccurrences.ContainsKey(num))
            {
                numToOccurrences[num]++;
            }
            else
            {
                numToOccurrences[num] = 1;
            }
        }

        var priorityQueue = new PriorityQueue<int, int>(
            Comparer<int>.Create((x, y) => y.CompareTo(x))
            );

        // add dictionary elements to priority queue (nlogn)
        foreach(var key in numToOccurrences.Keys)
        {
            priorityQueue.Enqueue(key, numToOccurrences[key]);
        }

        // pop from priority queue k times, add to output (logn)
        var output = new int[k];
        for(int i = 0; i < k; i++)
        {
            output[i] = priorityQueue.Dequeue();
        }

        return output;
    }
}
