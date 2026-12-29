public class Solution {
    public void islandsAndTreasure(int[][] grid) {
        int rows = grid.Length;
        int cols = grid[0].Length;
        Queue<(int, int)> q = new();
        int[][]dirs = {new int[]{1, 0}, new int[]{-1, 0}, new int[]{0, 1}, new int[]{0, -1}};
        for(int r = 0; r < rows; r++)
        {
            for(int c = 0; c < cols; c++)
            {
                if(grid[r][c] == 0)
                {
                    q.Enqueue((r,c));
                }
            }
        }
        if(q.Count == 0)
            return;
        while(q.Count > 0)
        {
            var (r,c) = q.Dequeue();
            foreach(var dir in dirs)
            {
                int row = r + dir[0];
                int col = c + dir[1];
                if(row < 0 || col < 0 || row >= rows || col >= cols || grid[row][col] != int.MaxValue)
                    continue;
                q.Enqueue((row,col));
                grid[row][col] = grid[r][c] + 1;
            }
        }
    }
}
