public class MedianFinder {

    private PriorityQueue<int, int> smallHeap;
    private PriorityQueue<int, int> largeHeap;

    public MedianFinder() {
        this.smallHeap = new PriorityQueue<int, int>();
        this.largeHeap = new PriorityQueue<int, int>();
    }
    
    public void AddNum(int num) {
        if(this.largeHeap.Count != 0 && num > this.largeHeap.Peek())
        {
            this.largeHeap.Enqueue(num, num);
        }
        else
        {
            this.smallHeap.Enqueue(num, - num);
        }

        if(this.smallHeap.Count > this.largeHeap.Count + 1)
        {
            int val = this.smallHeap.Dequeue();
            this.largeHeap.Enqueue(val, val);
        }
        else if(this.smallHeap.Count + 1 < this.largeHeap.Count)
        {
            int val = this.largeHeap.Dequeue();
            this.smallHeap.Enqueue(val, -val);
        }

    }
    
    public double FindMedian() {
        if(this.smallHeap.Count > this.largeHeap.Count)
            return this.smallHeap.Peek();
        else if(this.smallHeap.Count < this.largeHeap.Count)
            return this.largeHeap.Peek();
        else
            return (this.smallHeap.Peek() + this.largeHeap.Peek()) / 2.0;
    }
}

/**
 * Your MedianFinder object will be instantiated and called as such:
 * MedianFinder obj = new MedianFinder();
 * obj.AddNum(num);
 * double param_2 = obj.FindMedian();
 */