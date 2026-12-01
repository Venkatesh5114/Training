class PriorityQueue<T> where T : IComparable<T> {
   public void Enqueue(T value) {
      mQueue.Add (value);
      SiftUp (index++);
   }
   //public T Dequeue () { }

   public bool IsEmpty => mQueue.Count == 0;

   void SiftUp(int pos) {
      if (pos == 1) return;
      pos -= 1;
      T childNode = mQueue[pos];
      T parentNode = mQueue[pos / 2];
      if (parentNode.CompareTo (childNode) < 0) return;
      else {
         mQueue[pos / 2] = childNode;
         mQueue[pos] = parentNode;
         SiftUp (pos / 2);
      }
   }

   //T SiftDown () {
   //   (mQueue[1], mQueue[index - 1]) = ()
   //}

   List<T> mQueue = [];
   int index = 1;
}