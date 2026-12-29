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
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        
        var dummyNode = new ListNode(0);
        var node = dummyNode;
        while (list1 != null && list2 != null)
        {
            if (list2.val < list1.val)
            {
                node.next = list2;
                list2 = list2.next;
            }
            else
            {
                node.next = list1;
                list1 = list1.next;
            }
            node = node.next;
        }

        if (list1 != null)
        {
            node.next = list1;
        }
        else if (list2 != null)
        {
            node.next = list2;
        }

        return dummyNode.next;;
    }
}