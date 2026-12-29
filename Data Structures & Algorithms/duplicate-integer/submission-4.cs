public class Solution {
    public bool hasDuplicate(int[] nums) {
        Dictionary<int, int> hashMap = new();
        foreach(int num in nums)
        {
            if(hashMap.ContainsKey(num))
                return true;
            else
                hashMap.Add(num, 1);
        }
        return false;
    }
}