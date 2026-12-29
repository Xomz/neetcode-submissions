public class Solution {
    public int EvalRPN(string[] tokens) {
        var stack = new Stack<int>();

        foreach (var token in tokens)
        {
            if (token == "+")
            {
                var val1 = stack.Pop();
                var val2 = stack.Pop();
                stack.Push(val1 + val2);
            }
            else if (token == "-")
            {
                var val1 = stack.Pop();
                var val2 = stack.Pop();
                stack.Push(val2 - val1);
            }
            else if (token == "*")
            {
                var val1 = stack.Pop();
                var val2 = stack.Pop();
                stack.Push(val2 * val1);
            }
            else if (token == "/")
            {
                var val1 = stack.Pop();
                var val2 = stack.Pop();
                stack.Push(val2 / val1);
            }
            else 
            {
                int num;
                int.TryParse(token, out num);
                stack.Push(num);
            }
        }

        return stack.Pop();
    }
}
