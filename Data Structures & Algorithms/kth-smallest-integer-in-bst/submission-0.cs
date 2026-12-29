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
    public List<int> treeVals;
    public int KthSmallest(TreeNode root, int k) {
        treeVals = new List<int>();
        DFSWithList(root);
        // Console.Write("[");
        // foreach(var val in treeVals)
        // {
        //     Console.Write($"{val},");
        // }
        // Console.Write("]");

        return treeVals[k - 1];
    }

    public void DFSWithList(TreeNode node)
    {
        if (node == null)
        {
            return;
        }

        if (node.left != null)
        {
            DFSWithList(node.left);
        }

        treeVals.Add(node.val);
        DFSWithList(node.right);
    }
}
