public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var set = new Dictionary<int, int>();
        for(int i=0; i<nums.Length; i++)
        {
            int diff = target - nums[i];
            if(set.ContainsKey(diff))
            {
                return new int[] {set[diff], i};
            }
            set[nums[i]] = i;
        }
        
        return Array.Empty<int>();
    }
}
