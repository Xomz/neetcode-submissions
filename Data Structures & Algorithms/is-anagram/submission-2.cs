public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
        {
            return false;
        }

        var sChars = s.ToCharArray();
        Array.Sort(sChars);

        var tChars = t.ToCharArray();
        Array.Sort(tChars);

        for(int i = 0; i < s.Length; i++)
        {
            if (sChars[i] != tChars[i])
            {
                return false;
            }
        }

        return true;
    }

    private void PrintCharArray(char[] charArray)
    {
        foreach(var c in charArray)
        {
            Console.Write(c);
        }
        Console.WriteLine();
    }
}
