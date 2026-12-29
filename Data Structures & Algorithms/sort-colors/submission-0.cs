public class Solution {
    public void SortColors(int[] nums) {
        int l = 0, r = nums.Length - 1;
        int i = 0;
        while(i <= r)
        {
            if(nums[i] == 0)
            {
                Swap(nums, i, l);
                l++;
            }
            else if(nums[i] == 2)
            {
                Swap(nums, i, r);
                r--;
                i--;
            }
            i++;
        }
    }

    private void Swap(int[] nums, int i, int j)
    {
        int temp = nums[i];
        nums[i] = nums[j];
        nums[j] = temp;
    }
}