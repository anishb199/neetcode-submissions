public class Node
{
    public int Key {get; set;}
    public int Value {get; set;}
    public Node Prev {get; set;}
    public Node Next {get; set;}
    public Node(int key, int value)
    {
        Key = key;
        Value = value;
        Prev = null;
        Next = null;
    }
}
public class LRUCache {
    private int cap;
    private Dictionary<int, Node>cache;
    private Node left;
    private Node right;

    public LRUCache(int capacity) {
        cap = capacity;
        cache = new Dictionary<int, Node>();
        left = new Node(0,0);
        right = new Node(0, 0);
        left.Next = right;
        right.Prev = left;
    }
    
    public int Get(int key) {
        if(cache.ContainsKey(key))
        {
            Node node = cache[key];
            Remove(node); //remove from left(least)
            Insert(node); // insert for right(right)
            return node.Value;
        }
        return -1;
    }
    
    public void Put(int key, int value) {
        if(cache.ContainsKey(key))
        {
            Remove(cache[key]);
        }
        Node newNode = new Node(key, value);
        cache[key] = newNode;
        Insert(newNode);
        if(cache.Count > cap)
        {
            Node least = left.Next;
            Remove(least);
            cache.Remove(least.Key);
        }
    }

    public void Remove(Node node)
    {
        Node prev = node.Prev;
        Node next = node.Next;
        prev.Next = next;
        next.Prev = prev;
    }

    public void Insert(Node node)
    {
        Node prev = right.Prev;
        prev.Next = node;
        node.Prev = prev;
        node.Next = right;
        right.Prev = node;
    }
}
