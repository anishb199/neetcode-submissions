public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var map = new Dictionary<int, int>();
    var result = new int[2];
for(int i = 0; i < nums.Length; i++)
{
    var complement = target - nums[i];
    if(!map.ContainsKey(complement))
    {
        map[nums[i]] = i;
    }
    else
    {
        result[1] = i;
        result[0] = map[complement];
    }
}
return result;
    }
}
