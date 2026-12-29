public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var charFreqMap = new Dictionary<string, List<string>>();
foreach(string str in strs)
{
    var freqArray = new int[26];
    foreach(char c in str)
    {
        freqArray[c - 'a']++;
    }
    var word = string.Join(",", freqArray);
    if (!charFreqMap.ContainsKey(word))
    {
        charFreqMap[word] = new List<string>();
    }
    charFreqMap[word].Add(str);
}

return charFreqMap.Values.ToList();
    }
}
