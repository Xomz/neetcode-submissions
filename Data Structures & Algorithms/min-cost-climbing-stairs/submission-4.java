class Solution {
    public int minCostClimbingStairs(int[] cost) {
        int[] minCostArray = new int[cost.length];

        for (int i = 2; i < cost.length; i++)
        {
            int skipCost = cost[i - 2] + minCostArray[i - 2];
            int prevCost = cost[i - 1] + minCostArray[i - 1];
            
            minCostArray[i] = Math.min(skipCost, prevCost);
        }

        int skipCost = cost[cost.length - 2] + minCostArray[cost.length - 2];
        int prevCost = cost[cost.length - 1] + minCostArray[cost.length - 1];

        return Math.min(skipCost, prevCost);
    }
}
