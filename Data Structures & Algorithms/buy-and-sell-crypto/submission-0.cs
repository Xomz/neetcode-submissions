public class Solution {
    public int MaxProfit(int[] prices) {
        var maxProfit = 0;

        var i = 0; // catch prices = 0
        for (int j = 0; j < prices.Length; j++)
        {
            if(prices[j] <= prices[i])
            {
                i = j;
            }
            else
            {
                var profit = prices[j] - prices[i];
                if (profit > maxProfit)
                {
                    maxProfit = profit;
                }
            }
        }

        return maxProfit;
    }
}
