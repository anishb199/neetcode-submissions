public class Solution {
    public bool SearchMatrix(int[][] matrix, int target) {
        int rows = matrix.Length;
        int cols = matrix[0].Length;
        int top = 0, bottom = rows*cols - 1;
        while(top <= bottom)
        {
            int mid = (top + bottom) / 2;
            int midElement = matrix[mid / cols][mid % cols];
            if(midElement == target)
                return true;
            else if(midElement > target)
                bottom = mid - 1;
            else
                top = mid + 1;
        }

        return false;
    }
}
