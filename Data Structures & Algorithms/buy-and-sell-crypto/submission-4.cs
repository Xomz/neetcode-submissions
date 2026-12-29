public class Solution {
    public int MaxProfit(int[] prices) {
       var i = 1;
       var maxProfit = 0;
       var minPrice = prices[0];
       
       while (i < prices.Length)
       {
            minPrice = Math.Min(prices[i], minPrice);
            maxProfit = Math.Max(prices[i] - minPrice, maxProfit);
            i++;
       }

       return maxProfit;
    }
}
