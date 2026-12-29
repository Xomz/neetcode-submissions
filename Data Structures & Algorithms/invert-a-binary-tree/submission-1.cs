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
        if (root == null)
        {
            return null;
        }
        
        var stack = new Stack<TreeNode>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var currNode = stack.Pop();
            var leftNode = currNode.left;
            var rightNode = currNode.right;

            currNode.left = rightNode;
            currNode.right = leftNode;
            
            if (leftNode != null)
            {
                stack.Push(leftNode);
            }

            if (rightNode != null)
            {
                stack.Push(rightNode);
            }
        }

        return root;
    }
}
