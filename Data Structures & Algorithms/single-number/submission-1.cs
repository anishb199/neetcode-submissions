public class Solution {
    public int SingleNumber(int[] nums) {
        int el = nums[0];
        for(int i = 1; i < nums.Length; i++)
        {
            el ^= nums[i];
        }
        return el;
    }
}
