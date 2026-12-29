class Solution {
    public boolean isValid(String s) {
        Deque<Character> stack = new ArrayDeque<Character>();
        String openParentheses = "({[";
        String closingParentheses = ")}]";
        for (int i = 0; i < s.length(); i++)
        {
            Character c = s.charAt(i);
            if (openParentheses.indexOf(c) != -1)
            {
                stack.push(s.charAt(i));
            }
            else if (closingParentheses.indexOf(c) != -1)
            {
                if (stack.isEmpty())
                {
                    return false;
                }
                Character charOnStack = stack.pop();
                if (!matchesParentheses(charOnStack, c))
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        return stack.isEmpty();
    }

    private boolean matchesParentheses(Character open, Character close)
    {
        if (open.equals('('))
        {
            return close.equals(')');
        }
        if (open.equals('{'))
        {
            return close.equals('}');
        }
        if (open.equals('['))
        {
            return close.equals(']');
        }

        return false;
    }
}
