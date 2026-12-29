class Solution {
    public int climbStairs(int n) {
        if (n <= 3)
        {
            return n;
        }

        int skipPrev = 1;
        int prev = 2;
        int curr = 0;
        for (int i = 3; i <= n; i++)
        {
            curr = prev + skipPrev;
            skipPrev = prev;
            prev = curr;
        }

        return curr;
    }
}
