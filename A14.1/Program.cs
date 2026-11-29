namespace A14._1;

using System.Diagnostics;
using static Extensions;
using static System.Console;

class Program {
   static void Main () {
      Stopwatch timer = Stopwatch.StartNew ();
      var words = FileReader ("words.txt");
      var anagrams = words.GroupBy (a => new string ([.. a.Order ()]))
                          .MySelect (a => (Count: a.Count (), Words: a)).MyWhere (a => a.Count > 1)
                          .OrderByDescending (a => a.Count);
      foreach (var (Count, Words) in anagrams) {
         Write ($"{Count} ");
         foreach (var anagram in Words) {
            Write ($"{anagram} ");
         }
         WriteLine ();
      }
      timer.Stop ();
      WriteLine ($"Time taken: {timer.Elapsed}");
      //int[] arr = [1, 4, 193, -76];
      //string[] arr2 = ["apple", "abt", "bait", "yazo"];
      //WriteLine(arr.MyMin());
      //WriteLine (arr2.MyMin ());
      //WriteLine(arr.MyCount ());
      //WriteLine (arr.MyWhere ());
   }

   static IEnumerable<string> FileReader (string filename) {
      string line = "";
      using (var file = File.Open (filename, FileMode.Open))
      using (var sr = new StreamReader (file)) {
         for (; ; ) {
            int n = sr.Read ();
            if (n == -1) break;
            if (n == '\n') { yield return line; line = ""; continue; }
            if (n == '\r') { continue; }
            line += (char)n;
         }
         if (line != "") yield return line;
      }
   }
}


