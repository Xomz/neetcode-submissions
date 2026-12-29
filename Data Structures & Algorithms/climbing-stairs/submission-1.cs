public class Solution {
    public int ClimbStairs(int n) {     
        if (n <= 3)
        {
            return n;
        }
        
        // 1 -> 1
        // 2 -> 2
        // 3 -> 3
        // 4 -> 5
        // 5 -> 8
        // 6 - > 13

        var currNum = 4;
        var prevCombinations = 3;
        var skipCombinations = 2;
        var output = 5;
        while (currNum < n)
        {
            var temp = prevCombinations;
            skipCombinations = temp;
            prevCombinations = output;
            output = skipCombinations + prevCombinations;
            currNum++;
        }
        
        return output;
    }
}
