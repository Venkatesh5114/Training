using System.Runtime.CompilerServices;

public static class Extensions {
   public static IEnumerable<T> MyWhere<T> (this IEnumerable<T> able, Func<T, bool>? predicate = null) {
      foreach (var item in able) if (predicate == null || predicate (item)) yield return item;
   }

   public static IEnumerable<U> MySelect<T, U> (this IEnumerable<T> able, Func<T, U> transform) {
      foreach (var item in able) yield return transform (item);
   }

   public static T MyMin<T> (this IEnumerable<T> able) where T : IComparable<T> {
      T? min = default;
      bool first = true;
      foreach (var item in able) {
         if (first) { min = item; first = false; }
         if (item.CompareTo (min) < 0) min = item;
      }
      if (first || min == null) throw new InvalidOperationException ("Empty");
      return min;
   }

   public static int MyCount<T> (this IEnumerable<T> able, Func<T, bool>? predicate = null ) {
      int count = 0;
      foreach (var item in able) if (predicate == null|| predicate (item)) count++;
      return count;
   }
}