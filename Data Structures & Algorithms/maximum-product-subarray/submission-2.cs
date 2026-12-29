public class Solution {
    public int MaxProduct(int[] nums) {
        int n = nums.Length;
        int maxProduct = int.MinValue;
        int prefix = 1;
        int suffix = 1;
        for(int i = 0; i < n; i++)
        {
            prefix = prefix == 0 ? 1 : prefix;
            suffix = suffix == 0 ? 1 : suffix;
            prefix = prefix * nums[i];
            suffix = suffix * nums[n - i - 1];
            maxProduct = Math.Max(Math.Max(prefix, suffix),maxProduct);
        }
        return maxProduct;
    }
}
