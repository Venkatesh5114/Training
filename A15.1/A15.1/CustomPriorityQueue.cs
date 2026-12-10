// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// CustomPriorityQueueTests.cs
// Tests the custom priority queue implementation.
// ------------------------------------------------------------------------------------------------

namespace PriorityQueue;

#region class CustomPriorityQueue -----------------------------------------------------------------
public class CustomPriorityQueue<T> where T : IComparable<T> {
   #region Constructor ----------------------------------------------
   public CustomPriorityQueue () => mQueue = [];
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Returns true if the queue is empty</summary>
   public bool IsEmpty => mQueue.Count == 0;

   /// <summary>Returns the number of elements in the queue</summary>
   public int Count => mQueue.Count;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Clears all elements from the queue</summary>
   public void Clear () => mQueue.Clear ();

   /// <summary>Adds an element to the priority queue</summary>
   public void Enqueue (T value) {
      mQueue.Add (value);
      SiftUp (Count - 1);
   }

   /// <summary>Removes and returns the minimum element</summary>
   public T Dequeue () {
      if (Count == 0) throw new InvalidOperationException ("Queue is empty");
      T min = mQueue[FIRSTELEMENT];
      mQueue[0] = mQueue[^1];
      mQueue.RemoveAt (Count - 1);
      SiftDown (FIRSTELEMENT);
      return min;
   }
   #endregion

   #region Implementation -------------------------------------------
   // Moves the element up to maintain the heap property
   void SiftUp (int pos) {
      if (pos == 0) return;
      int parent = (pos - 1) / 2;
      if (mQueue[parent].CompareTo (mQueue[pos]) < 0) return;
      else {
         (mQueue[parent], mQueue[pos]) = (mQueue[pos], mQueue[parent]);
         SiftUp (parent);
      }
   }

   // Moves the element down to maintain the heap property
   void SiftDown (int pos) {
      int child = pos * 2 + 1;
      if (child > Count - 1) return;
      if (child < Count - 1 && mQueue[child + 1].CompareTo (mQueue[child]) < 0) ++child;
      if (child < Count) {
         if (mQueue[pos].CompareTo (mQueue[child]) <= 0) return;
      } else {
         (mQueue[child], mQueue[pos]) = (mQueue[pos], mQueue[child]);
         SiftDown (child);
      }
   }
   #endregion

   #region Private data ---------------------------------------------
   List<T> mQueue;
   #endregion

   #region Constants ------------------------------------------------
   const int FIRSTELEMENT = 0;
   #endregion
}
#endregion