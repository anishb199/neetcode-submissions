public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        // Heap Solution.

        // Step 1 : Count all occurrence in a HashMap
        var map = new Dictionary<int, int>();
        foreach(var num in nums)
        {
            if(map.ContainsKey(num))
                map[num]++;
            else
                map[num] = 1;
        }

        var minHeap = new PriorityQueue<int, int>();
        foreach(var entry in map)
        {
            minHeap.Enqueue(entry.Key, entry.Value);
            if(minHeap.Count > k)
                minHeap.Dequeue();
        }
        var res = new int[k];
        for(int i = 0; i < k; i++)
        {
            res[i] = minHeap.Dequeue();
        }
        return res;
    }
}
