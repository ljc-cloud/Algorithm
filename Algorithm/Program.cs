using Algorithm;

Console.WriteLine("Hello, World!");

//var sort = new SortBasic();
//int[] nums = [ 5, 2, 4, 1, 10, 3, 9];
////int[] nums = [3,5,1,4,2,9,7,16,10];

//sort.QuickSort(nums);

//sort.Print(nums);

var solution = new Solution();

int[] nums = [1];
var head = ListNode.Build(nums);

//solution.RemoveNthFromEnd(head, 1);

//solution.FourSum([-5, -4, -3, -2, -1, 0, 0, 1, 2, 3, 4, 5], 0);

solution.TopKFrequent([1, 1, 1, 2, 2, 3], 2);