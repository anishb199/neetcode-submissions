public class Solution {
    public double FindMedianSortedArrays(int[] nums1, int[] nums2) {
        int[] A = nums1;
        int[] B = nums2;

        if(A.Length > B.Length)
        {
            int[] temp = A;
            A = B;
            B = temp;
        }
        int low = 0, high = A.Length;
        int total = A.Length + B.Length;
        int half = (total + 1) / 2;
        while(low <= high)
        {
            int i  = (low + high) / 2;
            int j = half - i;
            int ALeft = i > 0 ? A[i - 1] : int.MinValue;
            int ARight = i < A.Length ? A[i] : int.MaxValue;
            int BLeft = j > 0 ? B[j - 1] : int.MinValue;
            int BRight = j < B.Length ? B[j] : int.MaxValue;
            if(ALeft <= BRight && BLeft <= ARight)
            {
                // odd or even for median?
                if(total % 2 != 0)
                    return Math.Max(ALeft, BLeft);
                return (Math.Max(ALeft, BLeft) + Math.Min(ARight, BRight)) / 2.0;
            }
            else if(ALeft > BRight)
            {
                high = i - 1;
            }
            else
            {
                low = i + 1;
            }
        }
        return -1;
    }
}
