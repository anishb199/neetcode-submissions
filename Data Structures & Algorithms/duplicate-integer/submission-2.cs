public class Solution {
    public bool hasDuplicate(int[] nums) {
        Dictionary<int, int> set = new();
        foreach(int item in nums)
        {
            if(set.ContainsKey(item))
                return true;
            else
                set.Add(item, 1);
        }
        return false;
    }
}