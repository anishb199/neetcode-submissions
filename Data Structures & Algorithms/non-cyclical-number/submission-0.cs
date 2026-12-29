public class Solution {
    public bool IsHappy(int n) {
        static int SumSquares(int n)
        {
            int sum = 0;
            while(n>0)
            {
                int lastDigit = n % 10;
                n = n/10;
                sum = sum + lastDigit*lastDigit;            
            }
            return sum;
        }
        HashSet<int> lookup = new HashSet<int>();
        while(true)
        {
            n = SumSquares(n);
            if(n == 1)
            {
                return true;
                
            }
            if(lookup.Contains(n))
            {
                return false;
            }
            lookup.Add(n);
        }
    }
}
