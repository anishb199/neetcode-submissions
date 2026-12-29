public class Solution {
    public bool IsValidSudoku(char[][] board) {
        Dictionary<int, HashSet<char>> cols = new();
        Dictionary<int, HashSet<char>> rows = new();
        Dictionary<string, HashSet<char>> squares = new();

        for(int r = 0; r < 9; r++)
        {
            for(int c = 0; c < 9; c++)
            {
                var curr = board[r][c];
                if(curr == '.')
                    continue;
                var squareKey = (r / 3) + "," + (c / 3);
                if((rows.ContainsKey(r) && rows[r].Contains(curr)) || 
                  (cols.ContainsKey(c) && cols[c].Contains(curr)) ||
                  (squares.ContainsKey(squareKey) && squares[squareKey].Contains(curr)))
                  {
                    return false;
                  }
                if(!rows.ContainsKey(r))
                    rows[r] = new HashSet<char>();
                if(!cols.ContainsKey(c))
                    cols[c] = new HashSet<char>();
                if(!squares.ContainsKey(squareKey))
                    squares[squareKey] = new HashSet<char>();
                
                rows[r].Add(curr);
                cols[c].Add(curr);
                squares[squareKey].Add(curr);
            }
        }

        return true;
    }
}
