public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        var output = new int[temperatures.Length];

        var stack = new Stack<int>();
        stack.Push(0);
        for (int i = 1; i < temperatures.Length; i++)
        {
            while (stack.Count > 0 && temperatures[i] > temperatures[stack.Peek()])
            {
                var ind = stack.Pop();
                output[ind] = i - ind;
            }
            stack.Push(i);
        }

        while(stack.Count != 0)
        {
            output[stack.Pop()] = 0;
        }

        return output;
    }
}
