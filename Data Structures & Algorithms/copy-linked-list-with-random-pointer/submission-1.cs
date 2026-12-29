/*
// Definition for a Node.
public class Node {
    public int val;
    public Node next;
    public Node random;
    
    public Node(int _val) {
        val = _val;
        next = null;
        random = null;
    }
}
*/

public class Solution {
    public Node copyRandomList(Node head) {
        Dictionary<Node, Node> map = new();
        Node curr = head;
        if(head == null)
            return null;

        // 1st Pass - Create Copy and Add in Map
        while(curr != null)
        {
            Node copy = new Node(curr.val);
            map.Add(curr, copy);
            curr = curr.next;
        }
        // 2nd Pass - Connect the pointers
        curr = head;
        while(curr != null)
        {
            Node copy = map[curr];
            copy.next = curr.next != null ?  map[curr.next] : null;
            copy.random = curr.random != null ? map[curr.random] : null;
            curr = curr.next;
        }

        return map[head];
    }
}
