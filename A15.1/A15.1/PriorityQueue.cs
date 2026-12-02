namespace Priority;
public class PriorityQueue<T> where T : IComparable<T> {
   public void Enqueue (T value) {
      Add (value, index);
      SiftUp (index++);
   }
   public T Dequeue () {
      if (index == 1) throw new InvalidOperationException ("Queue is empty");
      T min = mQueue[1];
      (mQueue[1], mQueue[index - 1]) = (mQueue[index - 1], default!);
      index--;
      SiftDown (1);
      return min;
   }

   public bool IsEmpty => index == 1;

   void SiftUp (int pos) {
      if (pos == 1) return;
      T childNode = mQueue[pos];
      T parentNode = mQueue[pos / 2];
      if (parentNode.CompareTo (childNode) < 0) return;
      else {
         mQueue[pos / 2] = childNode;
         mQueue[pos] = parentNode;
         SiftUp (pos / 2);
      }
   }
   void Add (T value, int pos) {
      if (mQueue.Length == pos) {
         T[] temp = new T[mQueue.Length * 2];
         for (int i = 0; i < mQueue.Length; i++) temp[i] = mQueue[i];
         mQueue = temp;
      }
      mQueue[pos] = value;
   }
   void SiftDown (int pos) {
      if (index == pos) return;
      else if (index - 1 == pos * 2 && mQueue[pos * 2].CompareTo (mQueue[pos]) < 0) {
         (mQueue[pos], mQueue[pos * 2]) = (mQueue[pos * 2], mQueue[pos]);
         return;
      } else if (index - 1 == pos * 2 + 1 && mQueue[pos * 2 + 1].CompareTo (mQueue[pos]) < 0) {
         (mQueue[pos], mQueue[pos * 2 + 1]) = (mQueue[pos * 2 + 1], mQueue[pos]);
         return;
      } else if (index - 1 >= pos * 2 + 1) {
         T parentNode = mQueue[pos];
         T childLeft = mQueue[pos * 2];
         T childRight = mQueue[pos * 2 + 1];
         if (parentNode.CompareTo (childLeft) < 0 && parentNode.CompareTo (childRight) < 0) return;
         else if (childLeft.CompareTo (childRight) < 0) {
            (mQueue[pos * 2], mQueue[pos]) = (parentNode, childLeft);
            SiftDown (pos * 2);
         } else {
            (mQueue[pos * 2 + 1], mQueue[pos]) = (parentNode, childRight);
            SiftDown (pos * 2 + 1);
         }
      } else return;
   }

   T[] mQueue = new T[CAPACITY];
   int index = 1;
   const int CAPACITY = 4;
}