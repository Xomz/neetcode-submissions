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

        while (currNode != null && !(list2 == null && list1 == null))
        {
            if (list2 == null && list1 != null) // list1 by default
            {
                // list 1 is next element
                var temp = list1.next;
                currNode.next = list1;
                list1 = temp;
            }
            else if (list2 != null && list1 == null) // list2 by default
            {
                // list 2 is next element
                var temp = list2.next;
                currNode.next = list2;
                list2 = temp;
            }
            else
            {
                if (list1.val <= list2.val)
                {
                    // list 1 is next element
                    var temp = list1.next;
                    currNode.next = list1;
                    list1 = temp; 
                }
                else
                {
                    // list 2 is next element
                    var temp = list2.next;
                    currNode.next = list2;
                    list2 = temp;
                }
            }
            currNode = currNode.next;
        }

        return listHead.next;
    }
}