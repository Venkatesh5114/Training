using Priority;
[TestClass]
public sealed class Test1 {
   [TestMethod]
   public void TestMethod1 () {
      List<int> nums = [];
      PriorityQueue<int> priorityQueue = new ();
      Random rnd = new ();
      for (int i = 0; i < 10; i++) {
         int rnum = rnd.Next (100);
         priorityQueue.Enqueue (rnum);
         nums.Add(rnum);
      }
      nums.Sort();
      int num = 0;
      while (!priorityQueue.IsEmpty) {
         Assert.AreEqual (nums[num], priorityQueue.Dequeue ());
         num++;
      }
   }
}
