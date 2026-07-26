
/// <summary>
/// 排序算法
/// </summary>
public class SortBasic
{
    /// <summary>
    /// 1.选择排序
    /// 无论什么数据进入时间复杂度都是O(n^2)
    /// 所以数据规模越小越好
    /// 非稳定排序，会改变相同元素间的相对位置
    /// </summary>
    /// <param name="nums"></param>
    public void SelectionSort(int[] nums)
    {
        int sortedIndex = 0;
        int len = nums.Length;
        while (sortedIndex < len) 
        { 
            int minIndex = sortedIndex;

            // 在未排序的部分找到最小值 nums[minIndex]
            for (int i = sortedIndex + 1; i < len; i++)
            {
                if (nums[i] < nums[minIndex])
                {
                    minIndex = i;
                }
            }

            // 交换
            (nums[sortedIndex], nums[minIndex]) = (nums[minIndex], nums[sortedIndex]);

            sortedIndex++;
        }
    }

    /// <summary>
    /// 2.冒泡排序
    /// 时间复杂度O(n^2)
    /// 稳定排序，相同元素间的相对位置不变
    /// </summary>
    /// <param name="nums"></param>
    public void BubbleSort(int[] nums)
    {
        int len = nums.Length;

        for (int i = 0; i < len; i++)
        {
            bool swaped = false;
            for (int j = 0; j < len - i - 1; j++)
            {
                // 逆序对，交换位置
                if (nums[j] > nums[j + 1])
                {
                    // 交换
                    (nums[j + 1], nums[j]) = (nums[j], nums[j + 1]);
                    swaped = true;
                }
            }
            // 如果没有发生交换，则代表整个数组已经完成排序
            if (!swaped) break;
        }
    }

    /// <summary>
    /// 3.插入排序
    /// 时间复杂度O(n^2)，在原数组已经大部分排好序后为O(n)
    /// 稳定排序，相同元素间的相对位置不变
    /// </summary>
    /// <param name="nums"></param>
    public void InsertSort(int[] nums)
    {
        int len = nums.Length;
        int sortedIndex = 0;

        while (sortedIndex < len)
        {
            int minIndex = sortedIndex;

            for (int i = sortedIndex; i < len; i++)
            {
                if (nums[minIndex] > nums[i])
                {
                    minIndex = i;
                }
            }
            int minValue = nums[minIndex];

            // 从minIndex往前所有的元素都右移一位
            for (int i = minIndex; i > sortedIndex; i--)
            {
                nums[i] = nums[i - 1];
            }

            nums[sortedIndex] = minValue;
            sortedIndex++;
        }
    }

    /// <summary>
    /// 4. 希尔排序
    /// 先将整个待排序的记录序列分割成为若干子序列（根据增量序列划分）分别进行直接插入排序，待整个序列中的记录"基本有序"时，再对全体记录进行依次直接插入排序
    /// </summary>
    /// <param name="nums"></param>
    public void ShellSort(int[] nums)
    {
        int len = nums.Length;
        // 增量序列h
        int h = 1;
        // while (h < len / 3) 确保最大增量适当小于数组长度，避免无意义的排序。
        while (h < len / 3)
        {
            // h = h * 3 + 1 是为了生成互质、指数增长的 Knuth 增量序列。
            h = h * 3 + 1;
        }

        // 通过不断缩小增量序列h，使整个数组基本有序
        while (h >= 1)
        {
            int sortedIndex = h;
            while (sortedIndex < len)
            {
                // 通过增量序列h，将原数组分割为若干子序列，并分别进行插入排序
                for (int i = sortedIndex; i >= h; i-=h)
                {
                    // 假设i = 4，h = 4，则是在比较 nums[0] 和 nums[4]
                    // i = 5,h = 4，则是在比较 nums[1] 和 nums[5]
                    if (nums[i - h] > nums[i])
                    {
                        (nums[i - h], nums[i]) = (nums[i], nums[i - h]);
                    }
                    else
                    {
                        // 减少子序列已经有序时的无谓比较
                        // 例如 h = 1时，整个数组已基本有序，尤其在后期排序时，sortedIndex之前的元素已经排好序了，不需要再次向前比较
                        break;
                    }
                }
                sortedIndex++;
            }

            // 不断缩小增量序列，直到变为1
            h = (int)MathF.Floor(h / 3);
        }
    }

    /// <summary>
    /// 5.快速排序
    /// </summary>
    /// <param name="nums"></param>
    public void QuickSort(int[] nums) 
    {
        QuickSortInternal(nums, 0, nums.Length - 1);
    }

    /// <summary>
    /// 获取轴元素并根据轴元素分割左右子数组递归排序
    /// </summary>
    /// <param name="nums"></param>
    /// <param name="start"></param>
    /// <param name="end"></param>
    private void QuickSortInternal(int[] nums, int start, int end) 
    {
        // 结束条件
        if (start >= end) return;

        // 1.获取轴元素，以最后一个元素为轴
        int pivot = nums[end];

        int len = nums.Length;

        int left = start;
        int right = end;

        bool leftSwaped = false;
        bool rightSwaped = false;

        while (left < right) 
        {
            // 要求：轴左边的元素都小于轴元素，右边的都大于轴元素
            // 由于以最后一个元素为轴，所以从左指针开始
            
            if (!leftSwaped && nums[left] > pivot) 
            {
                // 当左指针的元素大于轴元素时，交换左右指针指向的元素
                // 此时轴元素在左指针
                (nums[left], nums[right]) = (nums[right], nums[left]);
                right--;
                leftSwaped = true;
                rightSwaped = false;
            }
            else if (!leftSwaped && nums[left] <= pivot)
            {
                // 当左指针的元素<= 轴元素时，左指针++
                left++;
            }
            else if (!rightSwaped && nums[right] < pivot) 
            {
                // 当右指针的元素<轴元素时，交换左右指针指向的元素
                // 此时轴元素在右指针
                (nums[left], nums[right]) = (nums[right], nums[left]);
                left++;
                leftSwaped = false;
                rightSwaped = true;
            }
            else if (!rightSwaped && nums[right] >= pivot)
            {
                right--;
            }
        }
        // 结束循环时，轴元素已经处在了原数组的正确位置上（左边的比他小，右边的比他大）
        // 且左右指针指向了轴元素索引

        // 2.递归排序左侧数组和右侧数组
        // 左侧子数组排序 [start,轴元素索引-1]
        QuickSortInternal(nums, start, left - 1);
        // 右侧子数组排序 [轴元素索引+1, end]
        QuickSortInternal(nums, left + 1, end);

    }

    public void Print(int[] nums)
    {
        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write($"{nums[i]}  ");
        }
        Console.WriteLine();
    }
}