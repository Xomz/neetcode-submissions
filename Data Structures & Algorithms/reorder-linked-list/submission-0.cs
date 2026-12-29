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
    public void ReorderList(ListNode head) {
        // get list length 
        var listLength = ListLength(head);

        // get a reversed version of the back half of the list
        var backHalfOfList = GetBackHalfOfList(head, listLength);
        var reversedList = GetReversedList(backHalfOfList, listLength);
        PrintList(head);
        PrintList(reversedList);


        // splice the original and reversed lists
        var dummyNode = new ListNode(0);
        ListNode node = head;
        dummyNode.next = node;
        while (reversedList != null)
        {
            var nextHead = head.next;
            var nextReversed = reversedList.next;

            node.next = reversedList;
            node = node.next;
            node.next = nextHead;
            node = node.next;

            head = nextHead;
            reversedList = nextReversed;
        }

        head = dummyNode.next;
    }

    public ListNode GetBackHalfOfList(ListNode head, int length)
    {
        var listInd = 0;
        var nuHead = head;
        while (listInd < length / 2)
        {
            nuHead = nuHead.next;
            listInd++;
        }
        var nextNode = nuHead.next;
        nuHead.next = null;
        return nextNode;
    }

    public ListNode GetReversedList(ListNode head, int length)
    {
        ListNode prevNode = null;
        ListNode nextNode;

        while (head != null)
        {
            nextNode = head.next;
            head.next = prevNode; 
            prevNode = head;
            head = nextNode;
        }

        return prevNode;
    }

    public int ListLength(ListNode head)
    {
        var nuHead = head;
        var listLength = 0;
        while (nuHead != null)
        {
            listLength++;
            nuHead = nuHead.next;
        }
        return listLength;
    }

    public void PrintList(ListNode head)
    {
        Console.Write("[");
        while (head != null)
        {
            if (head.next == null)
            {
                Console.WriteLine($"{head.val}]");
                break;
            }
            Console.Write($"{head.val},");
            head = head.next;
        }
    }
}
