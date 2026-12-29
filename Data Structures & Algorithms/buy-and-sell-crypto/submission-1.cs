public class Solution {
    public int MaxProfit(int[] prices) {
        int start = 0;
        int end = 1;
        int maxProfit = 0;
        while (end < prices.Length)
        {
            if (prices[start] < prices[end])
            {   int currentProfit = prices[end] - prices[start];
                maxProfit = Math.Max(maxProfit, currentProfit);
            }
            else
            {
                start = end;
            }
            end++;
        }
            return maxProfit;
    }
}
