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
        // Space Complexity - O(n)
        // HashSet<ListNode> seen = new ();
        // ListNode curr = head;
        // while(curr != null)
        // {
        //     if(seen.Contains(curr))
        //         return true;
        //     seen.Add(curr);
        //     curr = curr.next;
        // }

        ListNode slow = head;
        ListNode fast = head;
        while(fast != null && fast.next != null)
        {
            fast = fast.next.next;
            slow = slow.next;
            if(slow == fast)
                return true;
        }
        return false;
    }
}
