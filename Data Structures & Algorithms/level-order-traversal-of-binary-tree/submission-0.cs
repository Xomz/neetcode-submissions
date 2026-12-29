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
        var output = new List<List<int>>();
      
        var treeQ = new Queue<List<TreeNode>>();
        if (root != null)
        {
            treeQ.Enqueue(new List<TreeNode> { root });
        }

        while (treeQ.Count > 0)
        {
            var levelList = treeQ.Dequeue().AsEnumerable();
            var levelVals = new List<int>();
            var nextLevelList = new List<TreeNode>();
            foreach(var treeNode in levelList)
            {
                levelVals.Add(treeNode.val);
                
                if (treeNode.left != null)
                {
                    nextLevelList.Add(treeNode.left);
                }
                
                if (treeNode.right != null)
                {
                    nextLevelList.Add(treeNode.right);
                }
            }
            if (nextLevelList.Count > 0)
            {
                treeQ.Enqueue(nextLevelList);
            }
            
            output.Add(levelVals);
        }

        return output;
    }
}
