public class Solution {
    public bool IsPalindrome(string s) {
        
        var pointerOne = 0;
        var pointerTwo = s.Length - 1;

        s = s.ToLower();
        var sArray = s.ToCharArray();

        while (pointerOne < pointerTwo)
        {
            if (!Char.IsLetterOrDigit(sArray[pointerOne]))
            {
                pointerOne++;
                continue;
            }
            if (!Char.IsLetterOrDigit(sArray[pointerTwo]))
            {
                pointerTwo--;
                continue;
            }

            if (sArray[pointerOne] != sArray[pointerTwo])
            {
                return false;
            }
            pointerOne++;
            pointerTwo--;
        }
        return true;
    }
}
