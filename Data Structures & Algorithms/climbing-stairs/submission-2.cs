public class Solution {
    public int ClimbStairs(int n) {     
        if (n <= 3)
        {
            return n;
        }

        var currNum = 4;
        var prevCombinations = 3;
        var skipCombinations = 2;
        var output = 5;
        while (currNum <= n)
        {
            var temp = prevCombinations;
            output = skipCombinations + prevCombinations;
            skipCombinations = temp;
            prevCombinations = output;
            currNum++;
        }
        
        return output;
    }
}
