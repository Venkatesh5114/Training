
using System.Diagnostics;
using Wordle;

[TestClass]
public sealed class WordleTest {
   [TestMethod]
   public void TestMethod1 () {
      WordBank wordBank = new ("guess.txt", "Validate.txt");
      WordleGame wordleGame = new (wordBank, "TRAIN");
      WordleViewModel wordleViewModel = new (wordleGame);
      TestImplementation test = new (wordleViewModel);
      test.RunTest ("BREAD\nCLOUD\nPLANT\nGRAPE\nSMILE\nTRAIN\n", "Output_1.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_1.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_1.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   #region Implementation -------------------------------------------
   // Returns true if both files are equal, else opens WinMerge to show the difference
   bool CheckTextFilesEqual (string reference, string output) {
      if (File.Exists (reference) && File.ReadAllText (reference) == File.ReadAllText (output))
         return true;
      Process.Start (@"C:\Program Files\WinMerge\WinMergeU.exe", $"\"{reference}\" \"{output}\"")?
                                                                                   .WaitForExit ();
      return false;
   }


   #endregion
   #region Private data ---------------------------------------------
   string mReferenceFilePath = Path.GetFullPath (@"..\..\..\Test_Reference", AppContext.BaseDirectory);
   string mOutputFilePath = Path.GetFullPath (@"..\..\..\", AppContext.BaseDirectory);
   #endregion
}
