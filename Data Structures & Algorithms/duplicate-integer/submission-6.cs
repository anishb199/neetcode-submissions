public class Solution {
    public bool hasDuplicate(int[] nums) {
        var map = new HashSet<int>();
        foreach(var item in nums)
        {
            if(!map.Add(item))
                return true;
        }
        return false;
    }
}