public class MyQueue {

    private Stack<int> _inStack;
    private Stack<int> _outStack;
    public MyQueue() {
        _inStack = new Stack<int>();
        _outStack = new Stack<int>();
    }

    public void Push(int x) {
        while(_outStack.Count > 0) { 
            int val = _outStack.Pop();
            _inStack.Push(val);
        }
        _inStack.Push(x);
    }

    public int Pop() {
        while(_inStack.Count > 0) {
            int val = _inStack.Pop();
            _outStack.Push(val);
        }
        return _outStack.Pop();
    }

    public int Peek() {
        while (_inStack.Count > 0) {
            int val = _inStack.Pop();
            _outStack.Push(val);
        }
        return _outStack.Peek();
    }

    public bool Empty() {
        return _inStack.Count == 0 && _outStack.Count == 0;
    }
}

/**
 * Your MyQueue object will be instantiated and called as such:
 * MyQueue obj = new MyQueue();
 * obj.Push(x);
 * int param_2 = obj.Pop();
 * int param_3 = obj.Peek();
 * bool param_4 = obj.Empty();
 */