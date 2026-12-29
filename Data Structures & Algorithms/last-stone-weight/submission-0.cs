public class Solution {
    public int LastStoneWeight(int[] stones) {
        var maxHeap = new  PriorityQueue<int, int>();
        foreach(int stone in stones)
        {
            maxHeap.Enqueue(stone, -stone);
        }

        while(maxHeap.Count > 1)
        {
            int maxStone = maxHeap.Dequeue();
            int secondMaxStone = maxHeap.Dequeue();
            if(maxStone != secondMaxStone)
            {
                maxHeap.Enqueue(maxStone - secondMaxStone, -(maxStone - secondMaxStone)); 
            }
        }

        return maxHeap.Count == 0 ? 0 : maxHeap.Peek();
    }
}
