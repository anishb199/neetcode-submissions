public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        int[] result = new int[n];
        for(int i = 0; i < n; i++)
        {
            result[i] = 1;
        }
        int preTemp = 1;
        for(int i = 0; i < n; i++)
        {
            result[i] *= preTemp;
            preTemp *= nums[i];
        }
        int postTemp = 1;
        for(int i = n - 1; i >=0; i--)
        {
            result[i] *= postTemp;
            postTemp *= nums[i];
        }

        return result;
    }
}
