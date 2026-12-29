public class Solution {
    public int SubarraySum(int[] nums, int k) {
        int currSum = 0;
        int ans = 0;
        Dictionary<int, int> map = new();
        map[0] = 1;

        foreach(int num in nums)
        {
            currSum = num + currSum;
            if(map.ContainsKey(currSum - k))
            {
                ans += map[currSum - k];
            }
            if(!map.ContainsKey(currSum))
                map[currSum] = 0;
            map[currSum]++;
        }
        return ans;
    }
}