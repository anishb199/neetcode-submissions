public class Solution {
    public int Reverse(int x) {
        int reverse = 0;
        while(x != 0)
        {
            int ones = x % 10;
            x = x / 10;
            if(reverse > int.MaxValue / 10 || (reverse == int.MaxValue / 10 && ones > int.MaxValue % 10))
                return 0;
            if(reverse < int.MinValue / 10 || (reverse == int.MinValue / 10 && ones < int.MinValue % 10))
                return 0;
            reverse = reverse * 10 + ones;
        }

        return reverse;
    }
}
