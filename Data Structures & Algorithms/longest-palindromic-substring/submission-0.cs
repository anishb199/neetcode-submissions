public class Solution {
    public string LongestPalindrome(string s) {
        int length = 0;
        int substringIndex = 0;
        for(int i = 0; i < s.Length; i++)
        {
            int left = i;
            int right = i;
            while(left >=0 && right < s.Length && s[left] == s[right])
            {
                if(right - left + 1 > length)
                {
                    length = right - left + 1;
                    substringIndex = left;
                }
                left--;
                right++;
            }
            left = i;
            right = i + 1;
            while(left >=0 && right < s.Length && s[left] == s[right])
            {
                if(right - left + 1 > length)
                {
                    length = right - left + 1;
                    substringIndex = left;
                }
                left--;
                right++;
            }
        }

        return s.Substring(substringIndex, length);
    }
}
