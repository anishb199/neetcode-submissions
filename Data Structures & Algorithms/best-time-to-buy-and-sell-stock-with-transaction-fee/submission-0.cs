public class Solution {
    public int MaxProfit(int[] prices, int fee) {
        int cash = 0;
        int hold = -prices[0];
        for(int i = 1; i < prices.Length; i++)
        {
            var newCash = Math.Max(cash, hold + prices[i] - fee);
            var newHold = Math.Max(hold, cash - prices[i]);
            cash = newCash;
            hold = newHold;
        }
        return cash;

    }
}
