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
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        // get 0-indexed position in list
        var targetIndex = GetStartingIndex(head, n);
        
        if (targetIndex == 0)
        {
            var nextNode = head.next;
            head.next = null;
            return nextNode;
        }

        // iterate through until position.next == target position
        var dummyNode = new ListNode(0);
        dummyNode.next = head;
        var currIndex = 0;
        while (currIndex < targetIndex - 1)
        {
            head = head.next;   
            currIndex++;
        }

        var targetNode = head.next;
        head.next = targetNode.next;
        targetNode.next = null;

        return dummyNode.next;
    }

    public int GetStartingIndex(ListNode head, int n)
    {
        var listLength = 0;
        while (head != null)
        {
            listLength++;
            head = head.next;
        }

        return listLength - n;
    }
}
