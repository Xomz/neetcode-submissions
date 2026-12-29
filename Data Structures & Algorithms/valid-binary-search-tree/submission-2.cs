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

        return IsValid(root, int.MinValue, int.MaxValue);
    }

    public bool IsValid(TreeNode root, int leftMinVal, int rightMaxVal)
    {
        if (root == null)
        {
            return true;
        }

        if (!(root.val > leftMinVal && root.val < rightMaxVal))
        {
            return false;
        }

        return IsValid(root.left, leftMinVal, root.val) && IsValid(root.right, root.val, rightMaxVal);
    }
}
