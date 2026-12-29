public class Solution {
    public bool IsValid(string s) {
        var bracketStack = new Stack<char>();

        foreach (var c in s.ToCharArray())
        {
            if (c == '[' || c == '(' || c == '{')
            {
                bracketStack.Push(c);
            }
            else
            {
                if (bracketStack.Count == 0)
                {
                    return false;
                }

                var openChar = bracketStack.Pop();

                if (c == ']' && openChar != '[')
                {
                    return false;
                }

                if (c == ')' && openChar != '(')
                {
                    return false;
                }

                if (c == '}' && openChar != '{')
                {
                    return false;
                }
            }
        }

        return bracketStack.Count == 0;
    }
}
