
public class MyLinkedListStack {
    private ListNode _head;


    public MyLinkedListStack() {

    }

    public void Push(int val) {
        if (_head == null) {
            _head = new ListNode(val);
            return;
        }
        ListNode newNode = new ListNode(val);
        newNode.next = _head;
        _head = newNode;
    }

    public int Pop() {
        if (_head == null) {
            Console.WriteLine("栈为空");
            return -1;
        }
        int val = _head.val;
        _head = _head.next;
        return val;
    }

    public int Peek() {
        return _head.val;
    }

    public bool IsEmpty() => _head != null;
}