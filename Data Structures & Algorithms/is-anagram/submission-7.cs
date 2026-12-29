public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length)
            return false;
        int[] freqArrayFirst = new int[26];
        int[] freqArraySecond = new int[26];
        foreach(char c in s)
        {
            freqArrayFirst[c -'a']++;
        }
        foreach(char c in t)
        {
            freqArraySecond[c - 'a']++;
        }
        for(int i = 0; i < 26; i++)
        {
            if(freqArraySecond[i] != freqArrayFirst[i])
                return false;
        }
        return true;

    }
}
