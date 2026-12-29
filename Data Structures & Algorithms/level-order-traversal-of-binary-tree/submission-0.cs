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
    public List<List<int>> LevelOrder(TreeNode root) {
        // classic BFS
        var result = new List<List<int>>();
        if(root == null) return result;
        Queue<TreeNode> q = new();
        q.Enqueue(root);
        while(q.Count > 0)
        {
            int qSize = q.Count;
            List<int> level = new List<int>();
            for(int i = 0; i < qSize; i++)
            {
                TreeNode currNode = q.Dequeue();
                level.Add(currNode.val);
                if(currNode.left != null)
                    q.Enqueue(currNode.left);
                if(currNode.right != null)
                    q.Enqueue(currNode.right);
            }

            result.Add(level);
        }

        return result;
    }
}
