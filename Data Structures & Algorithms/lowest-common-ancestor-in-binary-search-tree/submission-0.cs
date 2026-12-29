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
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        if (root == null)
        {
            return null;
        }

        var leftLCA = LowestCommonAncestor(root.left, p, q);
        var rightLCA = LowestCommonAncestor(root.right, p, q);

        if (leftLCA == null && rightLCA != null)
        {
            return rightLCA;
        } 
        else if (leftLCA != null && rightLCA == null)
        {
            return leftLCA;
        }

        // both null
        return IsAncestor(root, p, q) ? root : null;
    }

    private bool IsAncestor(TreeNode root, TreeNode p, TreeNode q) => ContainsNode(root, p) && ContainsNode(root, q);

    public bool ContainsNode(TreeNode root, TreeNode target)
    {
        if (root == null)
        {
            return false;
        }

        return root.val == target.val || ContainsNode(root.left, target) || ContainsNode(root.right, target);
    }
}
