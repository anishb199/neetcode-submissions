public class Solution {
    public List<int> MajorityElement(int[] nums) {
        int candidate1=0;
        int candidate2=1;
        int count1=0;
        int count2=0;
        foreach(var num in nums)
        {
            if(candidate1 == num)
                count1++;
            else if(candidate2 == num)
                count2++;
            else if(count1==0)
            {
                candidate1=num;
                count1=1;
            }

            else if(count2==0)
            {
                candidate2=num;
                count2=1;
            }
            else
            {
                count1--;
                count2--;
            }
        }
        int freq1=0;
        int freq2=0;
        int n = nums.Length;
        var ans = new List<int>();
        foreach(var num in nums)
        {
            if(candidate1== num)
                freq1++;
            else if(candidate2==num)
                freq2++;
        }
        if(freq1 > n/3)
            ans.Add(candidate1);
        if(freq2 > n/3)
            ans.Add(candidate2);
        return ans;
    }
}
