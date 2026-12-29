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
    public bool IsValidBST(TreeNode root) {
        if (root == null)
        {
            return true;
        }

        var isLeftValid = IsValidBST(root.left);
        var isRightValid = IsValidBST(root.right);

        return isLeftValid && isRightValid && IsLeftSideLessThan(root, root.left) && IsRightSideGreaterThan(root, root.right);
    }

    public bool IsLeftSideLessThan(TreeNode rootNode, TreeNode currNode)
    {
        if (currNode == null)
        {
            return true;
        }

        var isLeftValid = IsLeftSideLessThan(rootNode, currNode.left);
        var isRightValid = IsLeftSideLessThan(rootNode, currNode.right);

        return isLeftValid && isRightValid && currNode.val < rootNode.val;
    }

    public bool IsRightSideGreaterThan(TreeNode rootNode, TreeNode currNode)
    {
        if (currNode == null)
        {
            return true;
        }

        var isLeftValid = IsRightSideGreaterThan(rootNode, currNode.left);
        var isRightValid = IsRightSideGreaterThan(rootNode, currNode.right);

        return isLeftValid && isRightValid && currNode.val > rootNode.val;
    }
}
