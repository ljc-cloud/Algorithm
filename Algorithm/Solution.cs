using System.Collections;

namespace Algorithm;

/// <summary>
/// leetcode 算法题
/// </summary>
public class Solution
{
    #region 数组
    /// <summary>
    /// 704. 二分查找
    /// 给定一个 n 个元素有序的（升序）整型数组 nums 和一个目标值 target  ，写一个函数搜索 nums 中的 target，如果 target 存在返回下标，否则返回 -1。
    /// </summary>
    /// <param name="nums"></param>
    /// <param name="target"></param>
    /// <returns></returns>
    public int Search(int[] nums, int target)
    {
        int left = 0;
        int right = nums.Length - 1;
        while (left <= right)
        {
            int middle = left + (right - left) / 2;
            if (nums[middle] > target)
            {
                right = middle - 1;
            }
            else if (nums[middle] < target)
            {
                left = middle + 1;
            }
            else
            {
                return middle;
            }
        }

        return -1;
    }

    /// <summary>
    /// 27. 移除元素
    /// 给你一个数组 nums 和一个值 val，你需要 原地 移除所有数值等于 val 的元素。元素的顺序可能发生改变。然后返回 nums 中与 val 不同的元素的数量。
    /// </summary>
    /// <param name="nums"></param>
    /// <param name="val"></param>
    /// <returns></returns>
    public int RemoveElement(int[] nums, int val)
    {
        int slow = 0;
        for (int fast = 0; fast < nums.Length; fast++)
        {
            if (nums[fast] != val)
            {
                nums[slow++] = nums[fast];
            }
        }

        return slow;
    }

    /// <summary>
    /// 977. 有序数组的平方
    /// 给你一个按 非递减顺序 排序的整数数组 nums，返回 每个数字的平方 组成的新数组，要求也按 非递减顺序 排序。
    /// </summary>
    /// <param name="nums"></param>
    /// <returns></returns>
    public int[] SortedSquares(int[] nums)
    {
        int i;
        int j;

        for (i = 0, j = nums.Length - 1; i <= j;)
        {
            if (Math.Abs(nums[i]) > Math.Abs(nums[j]))
            {
                // swap
                (nums[i], nums[j]) = (nums[j], nums[i]);
                i++;
            }
            else
            {
                j--;
            }

        }

        for (i = 0; i < nums.Length; i++)
        {
            nums[i] *= nums[i];
        }
        return nums;
    }

    #endregion


    #region 链表

    /// <summary>
    /// 203. 移除链表元素
    /// </summary>
    /// <param name="head"></param>
    /// <param name="val"></param>
    /// <returns></returns>
    public ListNode RemoveElements(ListNode head, int val) 
    {
        if (head == null) return head;

        ListNode dummyHead = new ListNode();
        dummyHead.next = head;

        var cur = dummyHead;
        while (cur != null && cur.next != null) { 
            if (cur.next.val == val) {
                cur.next = cur.next.next;
            } else {
                cur = cur.next;
            }
        }

        return dummyHead.next;
    }

    /// <summary>
    /// 206. 反转链表
    /// </summary>
    /// <param name="head"></param>
    /// <returns></returns>
    public ListNode ReverseList(ListNode head) {
        var cur = head;
        ListNode pre = null;

        while (cur != null) {
            var next = cur.next;
            cur.next = pre;
            pre = cur;
            cur = next;
        }
        return pre;
    }

    /// <summary>
    /// 24. 两两交换链表中的节点
    /// </summary>
    /// <param name="head"></param>
    /// <returns></returns>
    public ListNode SwapPairs(ListNode head) {
        ListNode dummyHead = new ListNode();
        dummyHead.next = head;

        // 如果需要操作节点，需要拿到该节点的前一个节点
        var cur = dummyHead;
        while (cur.next != null && cur.next.next != null) {
            // 保存第一个节点
            var temp1 = cur.next;
            // 保存第三个节点，用于互换后，新的第二个节点的next指针
            var temp2 = cur.next.next.next;

            // 让第一个节点的前一个节点的next指向第二个节点 (实现前一个节点指向第二个节点)
            cur.next = cur.next.next;

            // 让第二个节点的next指向第一个节点（实现第一个节点和第二个节点的互换）
            cur.next.next = temp1;

            // 新的第二节点的next指向第三节点，完成两两互换操作
            temp1.next = temp2;

            // 更新cur指针，在下一对节点的前一个节点（新的第二节点）
            cur = temp1;
        }

        return dummyHead.next;
    }

    /// <summary>
    /// 19. 删除链表的倒数第 N 个结点
    /// </summary>
    /// <param name="head"></param>
    /// <param name="n"></param>
    /// <returns></returns>
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        ListNode dummyHead = new ListNode();
        dummyHead.next = head;

        ListNode fast = dummyHead;
        ListNode slow = fast;

        while (fast != null && fast.next != null) {
            fast = fast.next;
            if (n > 0) {
                n--;
            } else {
                slow = slow.next;
            }
        }

        // 结束循环后，slow指针即需要删除的节点的前一个节点
        slow.next = slow.next.next;

        return dummyHead.next;
    }

    #endregion


    #region 哈希表

    /// <summary>
    /// 242. 有效的字母异位词
    /// </summary>
    /// <param name="s"></param>
    /// <param name="t"></param>
    /// <returns></returns>
    public bool IsAnagram(string s, string t) {
        int[] map = new int[26];

        for (int i = 0; i < s.Length; i++) {
            int index = s[i] - 'a';
            map[index]++;
        }

        for (int i = 0; i < t.Length; i++) {
            int index = s[i] - 'a';
            map[index]--;
        }

        for(int i = 0; i < map.Length; i++) {
            if (map[i] != 0) return false;
        } 

        return true;
    }

    /// <summary>
    /// 349. 两个数组的交集
    /// </summary>
    /// <param name="nums1"></param>
    /// <param name="nums2"></param>
    /// <returns></returns>
    public int[] Intersection(int[] nums1, int[] nums2) {
        HashSet<int> set = new HashSet<int>();
        List<int> result = new List<int>();

        for (int i = 0; i < nums1.Length; i++) {
            set.Add(nums1[i]);
        }

        for (int i = 0; i < nums2.Length; i++) {
            if (set.Contains(nums2[i])) {
                result.Add(nums2[i]);
                set.Remove(nums2[i]);
            }
        }

        return result.ToArray();
    }

    /// <summary>
    /// 1. 两数之和
    /// </summary>
    /// <param name="nums"></param>
    /// <param name="target"></param>
    /// <returns></returns>
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> subMap = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++) { 
            if (subMap.ContainsKey(nums[i])) {
                // 找到了
                return [subMap[nums[i]], i];
            }
            subMap[target - nums[i]] = i;
        }

        return [];
    }

    /// <summary>
    /// 454. 四数相加 II
    /// </summary>
    /// <param name="nums1"></param>
    /// <param name="nums2"></param>
    /// <param name="nums3"></param>
    /// <param name="nums4"></param>
    /// <returns></returns>
    public int FourSumCount(int[] nums1, int[] nums2, int[] nums3, int[] nums4) {
        int result = 0;
        Dictionary<int, int> map = new Dictionary<int, int>();

        // 假设 nums1中元素为a nums2为b nums3为c nums4为d

        // 统计前两个数组 a+b中所有的结果和次数
        for (int i = 0; i < nums1.Length; i++) {
            for (int j = 0; j < nums2.Length; j++) { 
                int val = nums1[i] + nums2[j];
                if (map.ContainsKey(val)) {
                    map[val]++;
                }else {
                    map[val] = 1;
                }
            }
        }

        // 统计后两个数组与前两个数组的和为0的结果
        for (int i = 0; i < nums3.Length; i++) {
            for (int j = 0; j < nums4.Length; j++) {
                int sub = -(nums3[i] + nums4[j]);
                if (map.ContainsKey(sub)) {
                    result += map[sub];
                }
            }
        }
        return result;
    }

    /// <summary>
    /// 15. 三数之和
    /// 给你一个整数数组 nums ，判断是否存在三元组 [nums[i], nums[j], nums[k]] 满足 i != j、i != k 且 j != k ，
    /// 同时还满足 nums[i] + nums[j] + nums[k] == 0 。请你返回所有和为 0 且不重复的三元组。
    /// 注意：答案中不可以包含重复的三元组。
    /// </summary>
    /// <param name="nums"></param>
    /// <returns></returns>
    public IList<IList<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);

        List<IList<int>> result = new List<IList<int>>();

        for (int i = 0; i < nums.Length; i++) {
            if (nums[i] > 0) return result;
            if (i > 0 && nums[i] == nums[i - 1]) {
                // 第一个数字为nums[i]的元组结果已经在之前的循环获取到了(去重)
                continue;
            }

            int left = i + 1;
            int right = nums.Length - 1;
            while (left < right) {
                int val = nums[i] + nums[left] + nums[right];
                if (val > 0) {
                    // 整体结果大于0，需要缩小，right指针左移
                    right--;
                } else if (val < 0) {
                    // 整体结果小于0，需要放大，left指针右移
                    left++;
                } else {
                    // 收集结果
                    // 放在首位，特殊情况如 0，0，0，0，0，0 如果把下方的去重放到上面会忽略掉结果
                    result.Add(new List<int> { nums[i], nums[left], nums[right]});

                    // 避免出现特殊情况 0,1,1,1,1,-1,-1,-1,-1 再次去重
                    while (left + 1 < nums.Length && nums[left] == nums[left + 1]) {
                        left++;
                    }

                    while (right - 1 > 0 && nums[right] == nums[right - 1]) {
                        right--;
                    }
                    left++;
                    right--;
                }
            }
        }
        return result;
    }

    /// <summary>
    /// 18. 四数之和
    /// </summary>
    /// <param name="nums"></param>
    /// <param name="target"></param>
    /// <returns></returns>
    public IList<IList<int>> FourSum(int[] nums, int target) {
        Array.Sort(nums);
        List<IList<int>> result = new List<IList<int>>();

        for (int i = 0; i < nums.Length; i++) {
            if (nums[i] > target && nums[i] > 0) {
                return result;
            }
            if (i > 0 && nums[i] == nums[i - 1]) {
                continue;
            }
            for (int j = i + 1; j < nums.Length; j++) {
                if (j < nums.Length - 2 && nums[i] + nums[j] > target && nums[i] + nums[j] > 0) {
                    break;
                }
                if (j > i + 1 && nums[j] == nums[j - 1]) {
                    continue;
                }

                int left = j + 1;
                int right = nums.Length - 1;
                while (left < right) { 
                    int val = nums[i] + nums[j] + nums[left] + nums[right];
                    if (val > target) {
                        right--;
                    } else if (val < target) {
                        left++;
                    }else {
                        result.Add(new List<int> { nums[i], nums[j], nums[left], nums[right] });

                        while (left + 1 < nums.Length && nums[left] == nums[left + 1]) {
                            left++;
                        }

                        while (right - 1 > 0 && nums[right] == nums[right - 1]) {
                            right--;
                        }
                        left++;
                        right--;
                    }
                }
            }
        }

        return result;
    }

    #endregion

    #region 字符串

    /// <summary>
    /// 344. 反转字符串
    /// </summary>
    /// <param name="s"></param>
    public void ReverseString(char[] s) {
        int left = 0;
        int right = s.Length - 1;

        while(left < right) {
            (s[left], s[right]) = (s[right], s[left]);
            left++;
            right--;
        }
    }

    /// <summary>
    /// 541. 反转字符串 II
    /// </summary>
    /// <param name="s"></param>
    /// <param name="k"></param>
    /// <returns></returns>
    public string ReverseStr(string s, int k) {
        char[] arr = s.ToCharArray();
        for (int i = 0; i < arr.Length; i += 2 * k) {
            int left = i;
            int right = Math.Min(i + k - 1, arr.Length - 1);
            while (left < right) {
                (arr[left], arr[right]) = (arr[right], arr[left]);
                left++;
                right--;
            }
        }
        return new string(arr);
    }

    /// <summary>
    /// 151. 反转字符串中的单词
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public string ReverseWords(string s) {
        char[] arr = s.ToCharArray();
        ReverseString(arr);

        int slow = 0;
        int fast = 0;
        bool need = false;
        for (; fast < arr.Length; fast++) {
            if (arr[fast] != ' ') {
                arr[slow++] = arr[fast];
                need = true;
                continue;
            }
            if (need) {
                // 当进入此条件时，说明fast指针指向的单词已经到达了空格地区（即到达了单词的末尾+1）
                // 此时slow指针已经完成了fast指针单词的copy，只需要在后面一个索引添加空格
                arr[slow++] = ' ';
                need = false;
            }
        }

        int start = 0;
        int end = slow - 1;
        if (arr[slow - 1] == ' ') {
            end = slow - 2;
        }

        int left = 0;
        int right = 0;
        bool leftFlag = false;
        for (int i = 0; i <= end; i++) {
            if (arr[i] == ' ' || i == end) {
                right = i==end ? i : i - 1;
                left = leftFlag ? left : i;
                while (left < right) {
                    (arr[left], arr[right]) = (arr[right], arr[left]);
                    left++;
                    right--;
                }
                leftFlag = false;
            }else {
                if (!leftFlag) {
                    left = i;
                    leftFlag = true;
                }
            }
        }

        return new string(arr, start, end - start + 1);
    }

    /// <summary>
    /// 459. 重复的子字符串
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public bool RepeatedSubstringPattern(string s) {
        char[] arr = s.ToCharArray();
        string s1 = new string(arr, 1, arr.Length - 1);
        string s2 = new string(arr, 0, arr.Length - 1);
        string ss = s1 + s2;

        return ss.Contains(s);
    }

    #endregion

    #region 栈和队列

    /// <summary>
    /// 20. 有效的括号
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public bool IsValid(string s) {
        Stack<char> stack = new Stack<char>();

        for (int i = 0; i < s.Length; i++) { 
            if (s[i] == '(' || s[i] == '[' || s[i] == '{') {
                stack.Push(s[i]);
            } else if (s[i] == ')' && stack.Count > 0 && stack.Peek() == '(') {
                stack.Pop();
            } else if (s[i] == ']' && stack.Count > 0 && stack.Peek() == '[') {
                stack.Pop();
            } else if (s[i] == '}' && stack.Count > 0 && stack.Peek() == '{') {
                stack.Pop();
            }
        }
        return stack.Count == 0;
    }

    /// <summary>
    /// 1047. 删除字符串中的所有相邻重复项
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public string RemoveDuplicates(string s) {
        Stack<char> stack = new Stack<char>();
        for (int i = 0; i < s.Length; i++) { 
            if (i > 0 && stack.Count > 0 && s[i] == stack.Peek()) {
                stack.Pop();
                continue;
            }
            stack.Push(s[i]);
        }

        string result = string.Empty;
        while (stack.Count > 0) {
            result += stack.Pop();
        }


        return new string(result.Reverse().ToArray());
    }

    /// <summary>
    /// 150. 逆波兰表达式求值
    /// </summary>
    /// <param name="tokens"></param>
    /// <returns></returns>
    public int EvalRPN(string[] tokens) {
        Stack<int> numbers = new Stack<int>();

        for (int i = 0; i < tokens.Length; i++) {

            string s = tokens[i];
            if (int.TryParse(s, out int n)) {
                // 如果是数字
                numbers.Push(n);
            } else if (s == "+") {
                int num1 = numbers.Pop();
                int num2 = numbers.Pop();
                numbers.Push(num2 + num1);
            } else if (s == "-") {
                int num1 = numbers.Pop();
                int num2 = numbers.Pop();
                numbers.Push(num2 - num1);
            } else if (s == "*") {
                int num1 = numbers.Pop();
                int num2 = numbers.Pop();
                numbers.Push(num2 * num1);
            } else if (s == "/") {
                int num1 = numbers.Pop();
                int num2 = numbers.Pop();
                numbers.Push(num2 / num1);
            }

        }

        return numbers.Peek();
    }

    /// <summary>
    /// 239. 滑动窗口最大值
    /// </summary>
    /// <param name="nums"></param>
    /// <param name="k"></param>
    /// <returns></returns>
    public int[] MaxSlidingWindow(int[] nums, int k) {
        if (nums.Length < 2) return nums;
        var list = new List<int>();
        var deque = new Deque();
        int slow = 0, fast = 1;
        deque.Push(nums[0]);
        while (fast < nums.Length) {
            if (fast - slow + 1 <= k) {
                deque.Push(nums[fast]);
                if (fast == nums.Length - 1) {
                    list.Add(deque.GetMaxValue());
                    break;
                }
                fast++;
            } else {
                list.Add(deque.GetMaxValue());
                deque.Pop(nums[slow]);
                slow++;
            }
        }

        return list.ToArray();
    }
    
    class Deque {
        private readonly List<int> _q = new();
        public void Pop(int val) {
            if (_q.Count != 0 && _q[0] == val) {
                _q.RemoveAt(0);
            }
        }
        public void Push(int val) {
            while (_q.Count > 0 && val > _q[0]) {
                _q.RemoveAt(0);
            }
            while (_q.Count > 0 && val > _q[_q.Count - 1]) {
                _q.RemoveAt(_q.Count - 1);
            }
            _q.Add(val);
        }
        public int GetMaxValue() => _q[0];
    }

    /// <summary>
    /// 347. 前 K 个高频元素
    /// </summary>
    /// <param name="nums"></param>
    /// <param name="k"></param>
    /// <returns></returns>
    public int[] TopKFrequent(int[] nums, int k) {
        // 升序排列，优先级低的先出队
        PriorityQueue<int, int> priorityQueue = new PriorityQueue<int, int>(comparer: Comparer<int>.Create((x, y) =>  x.CompareTo(y) ));
        Dictionary<int, int> frequentMap = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++) {
            if (frequentMap.ContainsKey(nums[i])) {
                frequentMap[nums[i]]++;
            }else {
                frequentMap[nums[i]] = 1;
            }
        }

        foreach (var item in frequentMap) {
            priorityQueue.Enqueue(item.Key, item.Value);
            if (priorityQueue.Count > k) {
                priorityQueue.Dequeue();
            }
        }

        int[] result = new int[k];
        for (int i = result.Length - 1; i >= 0; i--) {
            result[i] = priorityQueue.Dequeue();
        }

        return result;
    }

    #endregion
}