public class Solution {
    public int OrangesRotting(int[][] grid) {
        int rows = grid.Length;
        int cols = grid[0].Length;
        Queue<(int, int)> q = new();
        int fresh = 0;
        int minutes = 0;
        for(int r = 0; r < rows; r++)
        {
            for(int c = 0; c < cols; c++)
            {
                if(grid[r][c] == 2)
                {
                    q.Enqueue((r, c));
                }
                else if(grid[r][c] == 1)
                {
                    fresh++;
                }
            }
        }

        int[][] directions = new int[][]
        {
            new int[] {0, 1},
            new int[] {0, -1},
            new int[] {1, 0},
            new int[] {-1, 0}
        };
        while(q.Count > 0 && fresh > 0)
        {
            int size = q.Count;
            minutes++;
            for(int i = 0; i < size; i++)
            {
                var(x, y) = q.Dequeue();
                foreach(var dir in directions)
                {
                    int nx = x + dir[0];
                    int ny = y + dir[1];
                    if(nx >= 0 && ny >= 0 && nx < rows && ny < cols && grid[nx][ny] == 1)
                    {
                        grid[nx][ny] = 2;
                        fresh--;
                        q.Enqueue((nx, ny));
                    }
                }
            }
        }

        return fresh == 0 ? minutes : -1;
    }
}
