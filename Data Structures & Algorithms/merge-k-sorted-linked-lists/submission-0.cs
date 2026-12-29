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
    public ListNode MergeKLists(ListNode[] lists) {
        // merge this list and next
        if (lists.Length == 0)
        {
            return null;
        }

        var mergedListHead = lists[0];
        for (int i = 1; i < lists.Length; i++)
        {
            mergedListHead = Merge2Lists(mergedListHead, lists[i]);
        }
        // take merged result and set it to current list

        return mergedListHead;
    }

    public ListNode Merge2Lists(ListNode list1, ListNode list2)
    {
        // merge lists; output head of new list
        var dummyNode = new ListNode(0);
        var node = dummyNode;
        ListNode nextNode;
        while (list1 != null && list2 != null)
        {
            if (list1.val < list2.val)
            {
                nextNode = list1.next;
                node.next = list1;
                list1 = nextNode;
            }
            else
            {
                nextNode = list2.next;
                node.next = list2;
                list2 = nextNode;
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

        return dummyNode.next;
    }
}
