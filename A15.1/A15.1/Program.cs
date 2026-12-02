using Priority;

class Program
{
    static void Main()
    {
      PriorityQueue<int> priorityQueue = new ();
      Random rnd = new ();
      for(int i = 0; i < 10; i++) priorityQueue.Enqueue (rnd.Next(100));
      while(!priorityQueue.IsEmpty) Console.WriteLine (priorityQueue.Dequeue());
    }
}
