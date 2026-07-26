
public class ListNode
{
    public int val;
    public ListNode next;

    public ListNode()
    {
        
    }

    public ListNode(int value)
    {
        this.val = value;
    }

    public static ListNode Build(int[] nums) {
        ListNode head = new ListNode();

        var temp = head;

        for (int i = 0; i < nums.Length; i++) {
            var val = nums[i];
            temp.val = val;
            if (i < nums.Length - 1) {
                var node = new ListNode();
                temp.next = node;
            }
            temp = temp.next;
        }

        return head;
    }

    public static void Print(ListNode head) 
    { 
        var temp = head;
        while (temp != null) {
            Console.Write($"{temp.val}  ");
            temp = temp.next;
        }
        Console.WriteLine();
    }

}

