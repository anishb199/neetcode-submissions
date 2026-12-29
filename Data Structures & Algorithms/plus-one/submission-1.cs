public class Solution {
    public int[] PlusOne(int[] digits) {
        int size = digits.Length;
        int i;
        for (i = digits.Length - 1; i >= 0; i--)
        {
            if (digits[i] < 9)
            {
                digits[i]++;
                return digits;
            }
            else
            {
                digits[i] = 0;
            }
        }
        var ans = new int[size + 1];
        ans[0] = 1;

        return ans;
    }
}
