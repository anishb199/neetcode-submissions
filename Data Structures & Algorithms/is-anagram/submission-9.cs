public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length)
            return false;
        var freq = new int[26];
        for(int i=0; i<s.Length; i++)
        {
            freq[s[i] - 'a']++;
        }
        for(int j=0; j<t.Length; j++)
        {
            freq[t[j] - 'a']--;
            if(freq[t[j] - 'a'] < 0)
                return false;
        }
        return true;
    }
}
