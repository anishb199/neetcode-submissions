public class Solution {
    public int Rob(int[] nums) {
        int first = 0;
        int second = 0;
        for(int i = 0; i < nums.Length; i++)
        {
            int temp = Math.Max(first + nums[i], second);
            first = second;
            second = temp; 
        }

        return second;
    }
}
