public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var ans = new List<List<string>>();
        var map = new Dictionary<string, List<string>>();
        foreach(var str in strs)
        {
            var freq = new int[26];
            for(int j=0; j<str.Length; j++)
            {
                    freq[str[j] - 'a']++;
            }
            var key = string.Join("#", freq);
            if(!map.ContainsKey(key))
            {
                map[key] = new List<string>();
            }
                map[key].Add(str);
        }
        foreach(var value in map.Values)
        {
            ans.Add(value);
        }
        return ans;
    }
}
