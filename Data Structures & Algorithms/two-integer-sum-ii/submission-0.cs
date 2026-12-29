public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int left = 0;
        int right = numbers.Length - 1;
        while(left < right)
        {
            int currSum = numbers[left] + numbers[right];
            if(currSum == target)
                return new int[2]{ left + 1, right + 1};
            else if(currSum < target)
                left++;
            else
                right--;
        }

        return default;
    }
}
