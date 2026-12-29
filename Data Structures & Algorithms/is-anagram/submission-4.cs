public class Solution {
    public bool IsAnagram(string s, string t) {
            var charFreq = new int[26];
            foreach(char c in s)
            {
                charFreq[c - 'a']++;
            }
            foreach(char c in t)
            {
                charFreq[c - 'a']--;
            }

            foreach(int num in charFreq)
            {
                if (num != 0)
                    return false;
            }

            return true;
    }
}
