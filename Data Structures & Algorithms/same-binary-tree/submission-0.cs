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
    public bool IsSameTree(TreeNode p, TreeNode q) {
        if (p == null || q == null)
        {
            return p == null && q == null;
        }

        var isLeftSame = IsSameTree(p.left, q.left);
        var isRightSame = IsSameTree(p.right, q.right);

        return isLeftSame && isRightSame && p.val == q.val;
    }
}
