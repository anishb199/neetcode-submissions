public class Solution {
    public int Rob(int[] nums) {
        int first = 0;
        int second= 0;
        return Math.Max(nums[0], Math.Max(HouseRobber(nums[1..]), HouseRobber(nums[..^1])));
    }

    public int HouseRobber(int[] nums)
    {
        int first = 0;
        int second = 0;

        foreach(int n in nums)
        {
            int temp = Math.Max(first + n, second);
            first = second;
            second = temp;
        }

        return second;
    }
}
