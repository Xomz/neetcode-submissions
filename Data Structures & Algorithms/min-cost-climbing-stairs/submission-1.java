class Solution {
    public int minCostClimbingStairs(int[] cost) {
        int prev = 0;
        int skipPrev = 0;
        int[] minCostArray = new int[cost.length];
        minCostArray[1] = 0;
        minCostArray[0] = 0;

        // cost = 1, 2, 3 | minCost = [0, 1, ...]
        for (int i = 2; i < cost.length; i++)
        {
            // i = 2 | skipCost = 1 | prevCost = 3 
            int skipCost = cost[i - 2] + minCostArray[i - 2];
            int prevCost = cost[i - 1] + minCostArray[i - 1];
            
            minCostArray[i] = Math.min(skipCost, prevCost);
        }

        int skipCost = cost[cost.length - 2] + minCostArray[cost.length - 2];
        int prevCost = cost[cost.length - 1] + minCostArray[cost.length - 1];

        return Math.min(skipCost, prevCost);
    }
}
