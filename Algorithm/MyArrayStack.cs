
public class MyArrayStack {
    private int[] _stack;
    private int _top = -1;
    private int _cap;

    public MyArrayStack(int cap) {
        _cap = cap;
        _stack = new int[cap];
        _top = -1;
    }

    public void Push(int val) {
        if (_top == _cap - 1) {
            Console.WriteLine("栈溢出");
            return;
        }
        _top++;
        _stack[_top] = val;
    }

    public int Pop() {
        if (_top == -1) {
            Console.WriteLine("栈为空");
            return -1;
        }
        return _stack[_top--];
    }

    public int Peek() {
        if (_top == -1) {
            Console.WriteLine("栈为空");
            return -1;
        }
        return _stack[_top];
    }

    public bool IsEmpty() => _top != -1;
}

