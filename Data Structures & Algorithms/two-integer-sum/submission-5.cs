public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> map = new();
        int[] ans = new int[2];
        for(int i = 0; i < nums.Length; i++)
        {
            int diff = target - nums[i];
            if(!map.ContainsKey(diff))
                map.Add(nums[i], i);
            else{
                ans[1] = i;
                ans[0] = map[diff];
            }
        }
        return ans;
    }
}
