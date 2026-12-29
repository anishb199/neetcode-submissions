public class Solution {
    public bool hasDuplicate(int[] nums) {
    var map = new Dictionary<int, int>();
foreach (int num in nums)
{
    if (map.ContainsKey(num))
        return true;
    else
        map.Add(num, num);
}

return false;
    }
}
