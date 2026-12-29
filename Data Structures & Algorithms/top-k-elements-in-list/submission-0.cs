public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        int n = nums.Length;
        var count = new Dictionary<int, int>();
        var buckets = new List<int>[n + 1];
        var res = new int[k];
        for(int i = 0; i < buckets.Length; i++)
        {
            buckets[i] = new List<int>();
        }

        foreach(int num in nums)
        {
            if(count.ContainsKey(num))
            {
                count[num]++;
            }
            else
            {
                count[num] = 1;
            }
        }

        foreach(var kvp in count)
        {
            buckets[kvp.Value].Add(kvp.Key);
        }

        foreach(var entry in count)
        {
            int index = 0;
            for(int i = buckets.Length - 1; i >0; i--)
            {
                foreach(int num in buckets[i])
                {
                    res[index++] = num;
                    if(index == k)
                        return res;
                }
            }
        }
        return res;
    }
}
