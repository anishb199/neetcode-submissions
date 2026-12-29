public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> count = new();
        List<int>[] freq = new List<int>[nums.Length + 1];
        for(int i = 0; i < freq.Length; i++)
        {
            freq[i] = new List<int>();
        }

        for(int i = 0; i < nums.Length; i++)
        {
            if(count.ContainsKey(nums[i]))
            {
                count[nums[i]]++;
            }
            else
            {
                count[nums[i]] = 1;
            }
        }

        foreach(var entry in count)
        {
            freq[entry.Value].Add(entry.Key);
        }

        int[] res = new int[k];
        int index = 0;
        for(int i = freq.Length - 1; i >0 && index < k; i--)
        {
            foreach(int n in freq[i])
            {
                res[index] = n;
                index++;
                if(index == k)
                return res;
            }
        }
        return res;
    }
}
