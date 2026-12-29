public class Solution {
    public static readonly int[] dr = new int[] {-1, 1, 0, 0};
    public static readonly int[] dc = new int[] {0, 0, -1, 1};

    public int NumIslands(char[][] grid) {
        if(grid == null || grid.Length == 0) return 0;
        int rows = grid.Length;
        int cols = grid[0].Length;
        int islands = 0;
        for(int r = 0; r < rows; r++)
        {
            for(int c = 0; c < cols; c++)
            {
                if(grid[r][c] == '1')
                {
                    islands++;
                    Queue<(int, int)> queue = new();
                    queue.Enqueue((r, c));
                    grid[r][c] = '0';
                    while(queue.Count > 0)
                    {
                        var(row, col) = queue.Dequeue();
                        for(int i = 0; i < 4; i++)
                        {
                            int nr = dr[i] + row;
                            int nc = dc[i] + col;
                            if(nr >= 0 && nc >= 0 && nr < rows && nc < cols && grid[nr][nc] == '1')
                            {
                                grid[nr][nc] = '0';
                                queue.Enqueue((nr, nc));
                            } 
                        }
                    }
                }
            }
        }
        return islands;
    }

}
