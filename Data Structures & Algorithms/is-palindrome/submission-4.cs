public class Solution {
    public bool IsPalindrome(string s) {
        var i = 0;
        var j = s.Length - 1;

        while (i < j)
        {
            while (i < s.Length && !char.IsLetterOrDigit(s[i]))
            {
                i++;
            }

            while (j > 0 && !char.IsLetterOrDigit(s[j]))
            {
                j--;
            }

            Console.Write($"i = {i}, j = {j}.");
            if (i < j && char.ToLower(s[i]) != char.ToLower(s[j]))
            {
                Console.Write($"{s[i]} != {s[j]}.");
                return false;
            }
            i++;
            j--;

            Console.WriteLine();
        }

        // Console.WriteLine($"Final condition. s[i] = {s[i]}, s[j] = {s[j]}");
        return true;
    }
}
