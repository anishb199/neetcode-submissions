public class Solution {
    public int UniquePaths(int m, int n) {
        int[,] dp = new int[m, n];
        int Dfs(int i, int j)
        {
            if(i == m - 1 || j == n - 1)
            	return 1;
            if( i >= m || j >= n)
            	return 0;
            if(dp[i,j] != 0)
            	return dp[i,j];
            dp[i,j] = Dfs(i + 1, j) + Dfs(i, j + 1);
            return dp[i,j];
        }
        return Dfs(0,0);
    }
}
