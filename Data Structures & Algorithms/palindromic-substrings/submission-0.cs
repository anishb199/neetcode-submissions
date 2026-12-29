public class Solution {
    public int CountSubstrings(string s) {
        int count = 0;
        for(int i= 0; i < s.Length; i++)
        {
            int left = i;
            int right = i;
            while(left >=0 && right < s.Length && s[left] == s[right])
            {
                count++;
                left--;
                right++;
            }
            left = i;
            right = i + 1;
            while(left >=0 && right < s.Length && s[left] == s[right])
            {
                count++;
                left--;
                right++;
            }
        }
        return count;
    }
}
