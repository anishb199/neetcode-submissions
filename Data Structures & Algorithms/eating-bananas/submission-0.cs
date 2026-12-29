public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int left = 1;
        int right = piles.Max();
        int res = right;
        while(left <= right)
        {
            int k = (left + right) / 2;
            int hours = 0;
            foreach(int pile in piles)
            {
                hours += (int)Math.Ceiling((double)pile/ k);
            }
            if (hours <= h)
            {
                res = Math.Min(res, k);
                right = k - 1; 
            }
            else
            {
                left = k + 1;
            }
        }
        return res;
    }
}
