// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleTest.cs
// Tests Wordle gameplay, input handling, and game outcomes using reference file comparisons
// ------------------------------------------------------------------------------------------------

using System.Diagnostics;
using Wordle;

#region class WordleTest --------------------------------------------------------------------------
[TestClass]
public sealed class WordleTest {
   #region Tests ----------------------------------------------------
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

   /// <summary>Tests the game when the user fails to guess the correct word within the maximum attempts</summary>
   [TestMethod]
   public void TestMethod2 () {
      WordBank wordBank = new ("guess.txt", "Validate.txt");
      WordleGame wordleGame = new (wordBank, "TRAIN");
      WordleViewModel wordleViewModel = new (wordleGame);
      TestImplementation test = new (wordleViewModel);
      test.RunTest ("BREAD\nCLOUD\nPLANT\nGRAPE\nSMILE\nSTART\n", "Output_2.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_2.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_2.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   /// <summary>Tests the game when the user guesses the correct word before reaching the maximum attempts</summary>
   [TestMethod]
   public void TestMethod3 () {
      WordBank wordBank = new ("guess.txt", "Validate.txt");
      WordleGame wordleGame = new (wordBank, "TRAIN");
      WordleViewModel wordleViewModel = new (wordleGame);
      TestImplementation test = new (wordleViewModel);
      test.RunTest ("GRAPE\nSMILE\nTRAIN\n", "Output_3.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_3.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_3.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   /// <summary>Tests the game when it is in progress</summary>
   [TestMethod]
   public void TestMethod4 () {
      WordBank wordBank = new ("guess.txt", "Validate.txt");
      WordleGame wordleGame = new (wordBank, "TRAIN");
      WordleViewModel wordleViewModel = new (wordleGame);
      TestImplementation test = new (wordleViewModel);
      test.RunTest ("CLOUD\nPLANT\nGRAPE\nSMILE\n", "Output_4.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_4.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_4.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   [TestMethod]
   /// <summary>Tests backspace and enter operation while entering the word</summary>
   public void TestMethod5 () {
      WordBank wordBank = new ("guess.txt", "Validate.txt");
      WordleGame wordleGame = new (wordBank, "TRAIN");
      WordleViewModel wordleViewModel = new (wordleGame);
      TestImplementation test = new (wordleViewModel);
      test.RunTest ("BREAD\nCLOUD\nPLANT\nGRA<<RA\nPE\nSMILE\nTRAIN\n", "Output_5.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_5.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_5.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   [TestMethod]
   /// <summary>Tests backspace operation and invalid word message after enter is pressed</summary>
   public void TestMethod6 () {
      WordBank wordBank = new ("guess.txt", "Validate.txt");
      WordleGame wordleGame = new (wordBank, "TRAIN");
      WordleViewModel wordleViewModel = new (wordleGame);
      TestImplementation test = new (wordleViewModel);
      test.RunTest ("BREAD\nCLOUD\nPLANT\nGRAPE\nSAAAA\n<<<<<TRAIN\n", "Output_6.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_6.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_6.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   /// <summary>Tests the game when the user exits without completing the current word</summary>
   [TestMethod]
   public void TestMethod7 () {
      WordBank wordBank = new ("guess.txt", "Validate.txt");
      WordleGame wordleGame = new (wordBank, "TRAIN");
      WordleViewModel wordleViewModel = new (wordleGame);
      TestImplementation test = new (wordleViewModel);
      test.RunTest ("CLOUD\nPLANT\nGRAPE\nSMILE", "Output_7.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_7.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_7.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }
   #endregion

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
#endregion