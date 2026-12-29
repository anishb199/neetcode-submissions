public class Solution {
    public bool ValidPalindrome(string s) {
        int l = 0, r = s.Length - 1;
        while(l < r)
        {
            if(s[l] != s[r])
            {
                var skipL = s.Substring(l + 1, r - l);
                var skipR = s.Substring(l, r - l);
                return IsPalindrome(skipL) || IsPalindrome(skipR);
            }
            l++;
            r--;
        }
        return true;
    }
    private bool IsPalindrome(string s)
    {
        int l = 0, r = s.Length - 1;
        while(l < r)
        {
            if(s[l] != s[r])
                return false;
            l++;
            r--;
        }
        return true;
    }
}