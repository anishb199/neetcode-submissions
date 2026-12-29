public class Solution {
    public int[] GetConcatenation(int[] nums) {
        var n = nums.Length;
        var index=0;
        var ans = new int[2*n];
        for(int i=0; i<2; i++)
        {
            for(int j=0; j<n; j++)
            {
                ans[index] = nums[j];
                index++;
            }
        }
        return ans;
    }
}