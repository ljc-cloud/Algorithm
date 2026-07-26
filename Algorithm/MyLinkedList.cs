public class MyLinkedList {

    private ListNode _dummyHead = new ListNode();
    private ListNode _head;
    private ListNode _tail;
    private int _length;

    public MyLinkedList() {

    }

    public int Get(int index) {
        if (index < 0 || index >= _length) return -1;

        var cur = _head;
        for (int i = 0; i < index; i++) {
            cur = cur.next;
        }
        return cur.val;
    }

    public void AddAtHead(int val) {
        ListNode newHead = new ListNode(val);
        newHead.next = _head;
        _head = newHead;
        _dummyHead.next = _head;
        if (_head.next == null) _tail = _head;
        _length++;
    }

    public void AddAtTail(int val) {
        ListNode newTail = new ListNode(val);
        if (_tail == null) {
            AddAtHead(val);
        }else {
            _tail.next = newTail;
            _tail = newTail;
        }
        _length++;
    }

    public void AddAtIndex(int index, int val) {
        if (index == 0) {
            AddAtHead(val);
            return;
        }
        if (index == _length) {
            AddAtTail(val);
            return;
        }

        var cur = _dummyHead;
        for (int i = 0; i < index; i++) {
            cur = cur.next;
        }
        ListNode node = new ListNode(val);
        node.next = cur.next;
        cur.next = node;
    }

    public void DeleteAtIndex(int index) {
        if (index < 0 || index >= _length) return;

        var cur = _dummyHead;
        for (int i = 0; i < index; i++) { 
            cur = cur.next;
        }
        if (cur.next != null)
            cur.next = cur.next.next;
        else
            cur.next = null;
    }

    public void Print() {
        ListNode.Print(_head);
    }
}

/**
 * Your MyLinkedList object will be instantiated and called as such:
 * MyLinkedList obj = new MyLinkedList();
 * int param_1 = obj.Get(index);
 * obj.AddAtHead(val);
 * obj.AddAtTail(val);
 * obj.AddAtIndex(index,val);
 * obj.DeleteAtIndex(index);
 */