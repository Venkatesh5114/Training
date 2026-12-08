// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// CustomPriorityQueueTests.cs
// Tests the custom priority queue implementation.
// ------------------------------------------------------------------------------------------------

using PriorityQueue;

[TestClass]
public sealed class PriorityQueueTest {
   [TestMethod]
   public void TestEmptyDequeue () {
      CustomPriorityQueue<int> priorityQueue = new ();
      Assert.ThrowsExactly<InvalidOperationException> (() => priorityQueue.Dequeue ());
   }

   [TestMethod]
   public void TestIsEmpty () {
      CustomPriorityQueue<int> priorityQueue = new ();
      Assert.IsTrue (priorityQueue.IsEmpty);
      priorityQueue.Enqueue (45);
      Assert.IsFalse (priorityQueue.IsEmpty);
      priorityQueue.Dequeue ();
      Assert.IsTrue (priorityQueue.IsEmpty);
   }

   [TestMethod]
   public void TestCount () {
      List<int> nums = [56, 23, 81, 14, 37, 68, 92, 5, 19, 31];
      CustomPriorityQueue<int> priorityQueue = new ();
      foreach (int num in nums) priorityQueue.Enqueue (num);
      int pos = 0;
      while (!priorityQueue.IsEmpty) {
         Assert.AreEqual (pos, nums.Count - priorityQueue.Count);
         priorityQueue.Dequeue ();
         pos++;
      }
   }

   [TestMethod]
   public void TestEnqueueDequeue1 () {
      List<int> nums = [42, 17, 65, 8, 29, 53, 74, 3, 12];
      CustomPriorityQueue<int> priorityQueue = new ();
      foreach (int num in nums) priorityQueue.Enqueue (num);
      nums.Sort ();
      int pos = 0;
      while (!priorityQueue.IsEmpty) {
         Assert.AreEqual (nums[pos], priorityQueue.Dequeue ());
         pos++;
      }
   }

   [TestMethod]
   public void TestEnqueueDeueue2 () {
      List<int> nums = [1, 5, 2, 1, 0, 9, 7, 6, 8, 4];
      CustomPriorityQueue<int> priorityQueue = new ();
      foreach (int num in nums) priorityQueue.Enqueue (num);
      nums.Sort ();
      int pos = 0;
      while (!priorityQueue.IsEmpty) {
         Assert.AreEqual (nums[pos], priorityQueue.Dequeue ());
         pos++;
      }
   }

   [TestMethod]
   public void TestRandom () {
      CustomPriorityQueue<int> priorityQueue = new ();
      Random random = new ();
      List<int> nums = [];
      for (int i = 0; i < 8; i++) {
         int rNum = random.Next (100);
         priorityQueue.Enqueue (rNum);
         nums.Add (rNum);
      }
      nums.Sort ();
      int pos = 0;
      while (!priorityQueue.IsEmpty) {
         Assert.AreEqual (nums[pos], priorityQueue.Dequeue ());
         pos++;
      }
   }
}
