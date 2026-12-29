public class Solution {
    public bool IsHappy(int n) {
        int slow = n, fast = n;
        while(true)
        {
            slow = SquareSum(slow);
            fast = SquareSum(SquareSum(fast));
            if(slow == fast)
                break;
        }
        return slow == 1;
    }
    public int SquareSum(int n)
    {
        int sum = 0;
        while(n > 0)
        {
            int ones = n % 10;
            sum += ones * ones;
            n /= 10;
        }
        return sum;
    }
}
