class Solution {
    public int minCostClimbingStairs(int[] cost) {
        int[] minCostArray = new int[cost.length];
        int skipCost = 0;
        int prevCost = 0;

        for (int i = 2; i < cost.length; i++)
        {
            skipCost = cost[i - 2] + minCostArray[i - 2];
            prevCost = cost[i - 1] + minCostArray[i - 1];
            
            minCostArray[i] = Math.min(skipCost, prevCost);
        }

        skipCost = cost[cost.length - 2] + minCostArray[cost.length - 2];
        prevCost = cost[cost.length - 1] + minCostArray[cost.length - 1];

        return Math.min(skipCost, prevCost);
    }
}
