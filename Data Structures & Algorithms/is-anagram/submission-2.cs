public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length)
        {
            return false;
        }
        var charToTrack = new Dictionary<char, int>();
        foreach(char c in s)
        {
            if(!charToTrack.ContainsKey(c))
            {
                charToTrack.Add(c,0);
            }
            else
            {
                charToTrack[c]++;
            }
        }
        foreach(char d in t)
        {
            if(!charToTrack.ContainsKey(d) || charToTrack[d] < 0)
            {
                return false;
            }
            else
            {
                charToTrack[d]--;
            }
        }
        return true;    
    }
}
