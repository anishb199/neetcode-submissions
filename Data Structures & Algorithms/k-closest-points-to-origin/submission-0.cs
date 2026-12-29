public class Solution {
    public int[][] KClosest(int[][] points, int k) {
        PriorityQueue<int[], int> minHeap = new();
        foreach(int[] point in points)
        {
            int distance = point[0] * point[0] + point[1] * point[1];
            minHeap.Enqueue(new int[] {distance, point[0], point[1]}, distance); 
        }

        int[][] result = new int[k][];
        for(int i = 0; i < k; i++)
        {
            int[] minDistance = minHeap.Dequeue();
            result[i] = new int[] {minDistance[1], minDistance[2]};
        }
        return result;
    }
}
