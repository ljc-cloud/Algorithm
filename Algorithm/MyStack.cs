public class MyStack {

    private Queue<int> _queue = new Queue<int>();

    public MyStack() {

    }

    public void Push(int x) {
        _queue.Enqueue(x);
    }

    public int Pop() {
        while (_queue.Count > 1) {
            int val = _queue.Dequeue();
            _queue.Enqueue(val);
        }
        return _queue.Dequeue();
    }

    public int Top() {
        while (_queue.Count > 1) {
            int val = _queue.Dequeue();
            _queue.Enqueue(val);
        }
        return _queue.Peek();
    }

    public bool Empty() {
        return _queue.Count == 0;
    }
}

/**
 * Your MyStack object will be instantiated and called as such:
 * MyStack obj = new MyStack();
 * obj.Push(x);
 * int param_2 = obj.Pop();
 * int param_3 = obj.Top();
 * bool param_4 = obj.Empty();
 */