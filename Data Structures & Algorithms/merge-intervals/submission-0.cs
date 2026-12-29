public class Solution {
    public int[][] Merge(int[][] intervals) {
        Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));
        var merged = new List<int[]>();
        merged.Add(intervals[0]);
        for(int i = 1; i < intervals.Length; i++)
        {
            var current = intervals[i];
            var last = merged[merged.Count - 1];
            if(current[0] <= last[1])
            {
                last[1] = Math.Max(current[1], last[1]);
            }
            else
            {
                merged.Add(current);
            }
        }
        return merged.ToArray();
    }
}
