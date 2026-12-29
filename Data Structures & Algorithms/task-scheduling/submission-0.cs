public class Solution {
    public int LeastInterval(char[] tasks, int n) {
        int[] freq = new int[26];
        foreach(char task in tasks)
        {
            freq[task - 'A']++;
        }
        PriorityQueue<int, int> maxHeap = new();
        foreach(int f in freq)
        {
            if(f > 0)
                maxHeap.Enqueue(f, -f);
        }
        Queue<(int, int)> cooldown = new Queue<(int, int)>();
        int time = 0;
        while(maxHeap.Count > 0 || cooldown.Count > 0)
        {
            time++;
            if(maxHeap.Count > 0)
            {
                int rem = maxHeap.Dequeue() - 1;
                if(rem > 0)
                {
                    cooldown.Enqueue((rem, time + n));
                }
            }

            if(cooldown.Count > 0 && cooldown.Peek().Item2 == time)
            {
                var(f, _) = cooldown.Dequeue();
                maxHeap.Enqueue(f, -f);
            }
        }

        return time;
    }
}
