/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     int val;
 *     TreeNode left;
 *     TreeNode right;
 *     TreeNode() {}
 *     TreeNode(int val) { this.val = val; }
 *     TreeNode(int val, TreeNode left, TreeNode right) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

class Solution {
    public int maxDepth(TreeNode root) {
        if (root == null)
        {
            return 0;
        }

        return depthHelper(root, 0);
    }

    public int depthHelper(TreeNode node, int currDepth)
    {
        if (node == null)
        {
            return currDepth;
        }

        int leftDepth = depthHelper(node.left, currDepth);
        int rightDepth = depthHelper(node.right, currDepth);

        return Math.max(leftDepth, rightDepth) + 1;
    }
}
