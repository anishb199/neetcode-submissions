public class Solution {
    public int[] SortArray(int[] nums) {
      // Merge Sort
      MergeSort(nums, 0, nums.Length - 1);
      return nums;   
    }
    private void MergeSort(int[] nums, int l, int r)
    {
        if(l == r) return;
        int m = (l + r) / 2;
        MergeSort(nums, l, m);
        MergeSort(nums, m + 1, r);
        Merge(nums, l, m, r);
    }

    private void Merge(int[] nums, int L, int M, int R)
    {
        int[] left = nums[L..(M + 1)];
        int[] right= nums[(M + 1)..(R+1)];
        int i = L, j= 0,  k = 0;
        while(j < left.Length && k < right.Length)
        {
            if(left[j] <= right[k])
            {
                nums[i++] = left[j++];
            }
            else
            {
                nums[i++] = right[k++];
            }
        }
        while(j < left.Length)
        {
            nums[i++] = left[j++];
        }
        while(k < right.Length)
        {
            nums[i++] = right[k++];
        }
    }
}