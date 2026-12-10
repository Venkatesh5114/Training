using PriorityQueue;
using System.Collections;

class Program {
   static void Main () {
      CustomPriorityQueue<int> queue = new ();
      List<int> nums = [85, 42, 96, 27, 42, 18, 74, 9, 51, 33];
      foreach (int num in nums) queue.Enqueue (num);
      nums.Sort ();
      int pos = 0, count = nums.Count;
      while (!queue.IsEmpty) {
         Console.WriteLine ($"{nums[pos]}  {queue.Dequeue ()}");
         pos++;
      }
   }
}
