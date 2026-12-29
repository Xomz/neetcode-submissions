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
    public bool IsSubtree(TreeNode root, TreeNode subRoot) {
        if (root == null)
        {
            return false;
        }

        var isLeftSubtree = IsSubtree(root.left, subRoot);
        var isRightSubtree = IsSubtree(root.right, subRoot);

        return isLeftSubtree || isRightSubtree || AreEqualTrees(root, subRoot);
    }

    private bool AreEqualTrees(TreeNode treeOne, TreeNode treeTwo)
    {
        if (treeOne == null || treeTwo == null)
        {
            return treeOne == treeTwo;
        }

        var isLeftEqual = AreEqualTrees(treeOne.left, treeTwo.left);
        var isRightEqual = AreEqualTrees(treeOne.right, treeTwo.right);
        
        return isLeftEqual && isRightEqual && treeOne.val == treeTwo.val;
    }
}
