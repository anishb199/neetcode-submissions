public class Solution {
    public int FindDuplicate(int[] nums) {
        int slow = 0;
        int fast = 0;
        while(true)
        {
            slow = nums[slow];
            fast = nums[nums[fast]];
            if(slow == fast)
            {
                break;
            }
        }
        int anotherSlow = 0;
        while(true)
        {
            slow = nums[slow];
            anotherSlow = nums[anotherSlow];
            if(slow == anotherSlow)
                return slow;
        }
    }
}
