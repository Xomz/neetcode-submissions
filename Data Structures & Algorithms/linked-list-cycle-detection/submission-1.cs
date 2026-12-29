/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
    public bool HasCycle(ListNode head) {
        
        var valSet = new Dictionary<int, ListNode>();

        while (head != null)
        {
            if (valSet.ContainsKey(head.val) && AreNodesEqual(valSet[head.val], head.next)) 
            {
                return true;
            }

            valSet[head.val] = head.next;
            head = head.next;
        }

        return false;
    }

    private bool AreNodesEqual(ListNode node1, ListNode node2)
    {
        if (node1 == null || node2 == null)
        {
            return false;
        }

        return node1.val == node2.val && node1.next == node2.next;
    }
}
