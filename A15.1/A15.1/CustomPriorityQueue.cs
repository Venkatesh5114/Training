// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// CustomPriorityQueue.cs
// Custom PriorityQueue implementation.
// ------------------------------------------------------------------------------------------------

namespace PriorityQueue;

public class CustomPriorityQueue<T> where T : IComparable<T> {
   public void Enqueue (T value) {
      mQueue.Add(value);
      SiftUp (Count);
   }
   public T Dequeue () {
      if (Count == 0) throw new InvalidOperationException ("Queue is empty");
      T min = mQueue[1];
      mQueue[1] = mQueue[^1];
      mQueue.RemoveAt (Count);
      SiftDown (1);
      return min;
   }

   public bool IsEmpty => Count == 0;

   public int Count => mQueue.Count - 1;

   void SiftUp (int pos) {
      if (pos == 1) return;
      T childNode = mQueue[pos];
      T parentNode = mQueue[pos / 2];
      if (parentNode.CompareTo (childNode) <= 0) return;
      else {
         mQueue[pos / 2] = childNode;
         mQueue[pos] = parentNode;
         SiftUp (pos / 2);
      }
   }

   void SiftDown (int pos) {
      int index = Count;
      if (index == pos) return;
      else if (index == pos * 2 && mQueue[pos * 2].CompareTo (mQueue[pos]) < 0) {
         (mQueue[pos], mQueue[pos * 2]) = (mQueue[pos * 2], mQueue[pos]);
         return;
      } else if (index >= pos * 2 + 1) {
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

   List<T> mQueue = [default!];
}