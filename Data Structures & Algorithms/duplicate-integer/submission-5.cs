public class Solution {
    public bool hasDuplicate(int[] nums) {
        var map = new HashSet<int>();
        foreach(var item in nums)
        {
            if(map.Contains(item))
                return true;
            else
                map.Add(item);
        }
        return false;
    }
}