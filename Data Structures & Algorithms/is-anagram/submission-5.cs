public class Solution {
    public bool IsAnagram(string s, string t) {
        int[] charFreqForS = new int[26];
        int[] charFreqForT = new int[26];
        foreach(char c in s)
        {
            charFreqForS[c - 'a']++;
        }
        foreach(char c in t)
        {
            charFreqForT[c - 'a']++;
        }
        for(int i = 0; i < 26; i++)
        {
            if(charFreqForS[i] != charFreqForT[i])
                return false;
        }
        return true;
    }
}
