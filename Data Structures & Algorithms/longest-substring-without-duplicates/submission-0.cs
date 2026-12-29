public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int l = 0;
        int length = 0;
        HashSet<char> set = new();
        for(int r = 0; r < s.Length; r++)
        {
            while(set.Contains(s[r]))
            {
                set.Remove(s[l]);
                l++;
            }
            set.Add(s[r]);
            length = Math.Max(length, r - l + 1);
        }

        return length;
    }
}
