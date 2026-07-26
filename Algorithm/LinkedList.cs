
public class LinkedList
{
    private ListNode _head;

    public LinkedList()
    {

    }

    /// <summary>
    /// 向链表头插入节点
    /// </summary>
    /// <param name="value"></param>
    public void InsertToHead(int value)
    {
        // 1. 链表为空
        var temp = new ListNode(value);
        temp.next = _head;
        _head = temp;
    }

    /// <summary>
    /// 从头节点移除元素
    /// </summary>
    public void RemoveFromHead() 
    { 
        if (_head == null) return;

        var temp = _head.next;
        _head = temp;
    }


    /// <summary>
    /// 向链表任意位置之后插入节点
    /// </summary>
    /// <param name="value"></param>
    /// <param name="n"></param>
    public void InsertTo(int value, int n)
    {
        // 1. 是否是向头节点插入
        if (n == 0)
        {
            InsertToHead(value);
            return;
        }

        var node = new ListNode(value);
        var temp = _head;
        for (int i = 0; i < n - 1; i++) 
        {
            temp = temp.next;
            if (temp == null)
            {
                throw new InvalidOperationException("插入位置超过链表大小");
            }
        }
        node.next = temp.next;
        temp.next = node;
    }

    /// <summary>
    /// 向链表末尾节点插入
    /// </summary>
    /// <param name="value"></param>
    public void Insert(int value) 
    {
        if (_head == null) 
        {
            InsertToHead(value);
            return;
        }
        var temp = _head;
        while (temp.next != null)
        {
            temp = temp.next;
        }
        var node = new ListNode(value);
        temp.next = node;
    }

    /// <summary>
    /// 删除链表任意位置的元素
    /// </summary>
    /// <param name="n"></param>
    public void RemoveAt(int n)
    {
        if (n == 1) 
        {
            RemoveFromHead();
            return;
        }

        var temp = _head;
        for (int i = 0; i < n - 2; i++)
        {
            temp = temp.next;
            if (temp == null)
            {
                throw new InvalidOperationException("插入位置超过链表大小");
            }
        }
        temp.next = temp.next.next;
    }

    /// <summary>
    /// 反转链表 - 迭代法
    /// </summary>
    public void Reverse_Iterate()
    {
        var temp = _head;
        ListNode pre = null;
        while (temp != null)
        { 
            var next = temp.next;
            temp.next = pre;
            pre = temp;
            temp = next;
        }
        _head = pre;
    }

    /// <summary>
    /// 反转链表 - 递归法
    /// </summary>
    public void Reverse_Recurse() 
    {
        Reverse_RecurseInternal(_head, null);
    }

    private void Reverse_RecurseInternal(ListNode cur, ListNode pre)
    {
        if (cur == null) 
        {
            return;
        }
        var next = cur.next;
        cur.next = pre;
        _head = cur;
        Reverse_RecurseInternal(next, cur);
    }

    public void Print()
    {
        var temp = _head;
        while (temp != null)
        {
            Console.Write($"{temp.val}  ");
            temp = temp.next;
        }
        Console.WriteLine();
    }

    public void Print_Recurse()
    {
        Print_RecurseInternal(_head);
    }
    private void Print_RecurseInternal(in ListNode cur)
    {
        if (cur == null)
        {
            Console.WriteLine();
            return;
        }
        Console.Write($"{cur.val}  ");
        Print_RecurseInternal(cur.next);
    }
}
