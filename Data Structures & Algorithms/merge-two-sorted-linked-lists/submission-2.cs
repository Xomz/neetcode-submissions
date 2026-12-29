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
        var listHead = new ListNode();
        var currNode = listHead;

        while (list1 != null || list2 != null)
        {
            if (list2 == null) // list1 by default
            {
                currNode.next = list1;
                list1 = list1.next;
            }
            else if (list1 == null) // list2 by default
            {
                currNode.next = list2;
                list2 = list2.next;;
            }
            else
            {
                if (list1.val <= list2.val)
                {
                    // list 1 is next element
                    currNode.next = list1;
                    list1 = list1.next; 
                }
                else
                {
                    // list 2 is next element
                    currNode.next = list2;
                    list2 = list2.next;
                }
            }
            currNode = currNode.next;
        }

        return listHead.next;
    }
}