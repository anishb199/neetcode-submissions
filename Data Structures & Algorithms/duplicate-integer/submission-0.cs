public class Solution {
    public bool hasDuplicate(int[] nums) {
        var ans = new Dictionary<int, int>();
        for(int i=0; i< nums.Length; i++)
        {
            if(ans.ContainsKey(nums[i]))
            {
                return true;
            }
            else
            {
                ans.Add(nums[i], i);
            }
        }
        return false;
    }
}
