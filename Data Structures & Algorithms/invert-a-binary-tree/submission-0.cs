/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public TreeNode InvertTree(TreeNode root) {
        // BFS

        if(root == null) return null;
        Queue<TreeNode> q = new();
        q.Enqueue(root);
        while(q.Count > 0)
        {
            TreeNode current = q.Dequeue();
            TreeNode temp = current.left;
            current.left = current.right;
            current.right = temp;

            if(current.left != null)
                q.Enqueue(current.left);
            if(current.right != null)
                q.Enqueue(current.right); 
        }

        return root;
    }
}
