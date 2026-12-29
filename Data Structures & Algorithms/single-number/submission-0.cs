public class Solution {
    public int SingleNumber(int[] nums) {
         var lookup = new HashSet<int>();
            for (int i = 0; i < nums.Length; i++)
            {
                if (!lookup.Contains(nums[i]))
                {
                    lookup.Add(nums[i]);
                }
                else
                {
                    lookup.Remove(nums[i]);
                }
            }
            return lookup.First();
    }
}
