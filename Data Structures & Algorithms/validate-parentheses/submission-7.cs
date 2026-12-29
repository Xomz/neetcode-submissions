public class Solution {
    public bool IsValid(string s) {
        var brackStack = new Stack<char>();

        foreach (var c in s.ToCharArray())
        {
            if (c == '(' || c == '[' || c == '{') // open brackets
            {
                brackStack.Push(c);
            }
            else
            {
                if (brackStack.Count == 0) // close bracket with no accompanying open
                {
                    return false;
                }
                
                var openBracket = brackStack.Pop();
                if (c == ')' && openBracket != '('
                 || c == ']' && openBracket != '['
                 || c == '{' && openBracket != '}')
                {
                    return false;
                }
            }
        }

        return brackStack.Count == 0;
    }
}
