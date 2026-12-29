public class Solution {
    public int Trap(int[] height) {
        if(height == null || height.Length == 0)
            return 0;
        int totalWater = 0;
        int left = 0;
        int right = height.Length - 1;
        int leftMax = height[left];
        int rightMax = height[right];

        while(left < right)
        {
            if(leftMax < rightMax)
            {
                left++;
                leftMax = Math.Max(leftMax, height[left]);
                totalWater += leftMax - height[left];
            }
            else
            {
                right--;
                rightMax = Math.Max(rightMax, height[right]);
                totalWater += rightMax - height[right];
            }
        }

        return totalWater;
    }
}
