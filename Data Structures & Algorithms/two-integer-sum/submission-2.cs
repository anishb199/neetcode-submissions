public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var lookup = new Dictionary<int, int>();
        var ans = new int[2];
        for(int i=0; i< nums.Length; i++)
        {
            if(lookup.ContainsKey(target-nums[i]))
            {
                if(lookup[target-nums[i]] > i)
                {
                    ans[0] = i;
                    ans[1] = lookup[target - nums[i]];
                    return ans;
                }
                else
                {
                    ans[1] = i;
                    ans[0] = lookup[target - nums[i]];
                    return ans;
                }
            }
            else
            {
                lookup.Add(nums[i], i);
            }
        }
        return null;
    }
}
