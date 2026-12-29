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

    public Dictionary<int, int> _InOrderValToRootMap;
    
    int _PreorderIndex = 0;
    
    public TreeNode BuildTree(int[] preorder, int[] inorder) {
        _InOrderValToRootMap = new Dictionary<int, int>();
        for (int i = 0; i < inorder.Length; i++)
        {
            _InOrderValToRootMap[inorder[i]] = i;
        }


        return DFS(preorder, 0, 0, inorder.Length - 1);
    }

    public TreeNode DFS(int[] preorder, int preorderIndex, int l, int r)
    {
        if (l > r)
        {
            return null;
        }

        var rootVal = preorder[_PreorderIndex++];

        var root = new TreeNode(rootVal);
        var mid = _InOrderValToRootMap[rootVal];
        
        root.left = DFS(preorder, preorderIndex, l, mid - 1);
        root.right = DFS(preorder, preorderIndex, mid + 1, r);
        
        return root;
    }
}
