// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// CustomPriorityQueueTests.cs
// Tests the custom priority queue implementation.
// ------------------------------------------------------------------------------------------------

using PriorityQueue;

#region class CustomPriorityQueueTest -------------------------------------------------------------
[TestClass]
public sealed class CustomPriorityQueueTest {
   public CustomPriorityQueueTest () {
      queue = new ();
   }
   #region Tests ----------------------------------------------------
   [TestMethod]
   public void TestEmptyDequeue () {
      queue.Clear ();
      bool isException = false;
      try {
         queue.Dequeue ();
      } catch (InvalidOperationException) { isException = true; }
      Assert.IsTrue (isException);
      Assert.IsTrue (queue.IsEmpty);
      queue.Enqueue (45);
      Assert.IsFalse (queue.IsEmpty);
      queue.Dequeue ();
      Assert.IsTrue (queue.IsEmpty);
   }

   [TestMethod]
   public void TestEnqueueDequeue2 () {
      queue.Clear ();
      List<int> nums = [85, 42, 96, 27, 42, 18, 74, 9, 51, 33];
      foreach (int num in nums) queue.Enqueue (num);
      nums.Sort ();
      int pos = 0, count = nums.Count;
      while (!queue.IsEmpty) {
         Assert.AreEqual (count--, queue.Count);
         Assert.AreEqual (nums[pos], queue.Dequeue ());
         pos++;
      }
   }

   [TestMethod]
   public void TestRandom () {
      queue.Clear ();
      Random random = new ();
      List<int> nums = [];
      for (int i = 0; i < 10; i++) {
         int rNum = random.Next (100);
         queue.Enqueue (rNum);
         nums.Add (rNum);
      }
      nums.Sort ();
      int pos = 0;
      while (!queue.IsEmpty) {
         Assert.AreEqual (nums[pos], queue.Dequeue ());
         pos++;
      }
   }
   #endregion

   CustomPriorityQueue<int> queue;
}
#endregion