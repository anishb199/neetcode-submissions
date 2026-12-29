public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> set = new();
        foreach(int item in nums)
        {
            if(set.Contains(item))
                return true;
            else
                set.Add(item);
        }
        return false;
    }
}