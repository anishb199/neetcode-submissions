public class Solution {
    public int MajorityElement(int[] nums) {
        int ele = 0;
        int count = 0;
        foreach(int num in nums)
        {
            if(count == 0)
                ele = num; // select a candidate
            count += (num == ele ) ? 1 : -1;
        }
        return ele;
        
    }
}