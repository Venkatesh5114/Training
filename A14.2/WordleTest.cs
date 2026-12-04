using System.Diagnostics;

[TestClass]
public sealed class WordleTest {
   #region Tests ----------------------------------------------------
   /// <summary>Tests where the user wins the game</summary>
   [TestMethod]
   public void TestMethod1 () {
      Wordle wordle = new ();
      wordle.RunTest ("BREAD\nCLOUD\nPLANT\nGRAPE\nSMILE\nTRAIN\n", "TRAIN", "Output_1.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_1.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_1.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   /// <summary>Tests where the user lost the game</summary>
   [TestMethod]
   public void TestMethod2 () {
      Wordle wordle = new ();
      wordle.RunTest ("BREAD\nCLOUD\nPLANT\nGRAPE\nSMILE\nSTART\n", "TRAIN", "Output_2.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_2.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_2.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   /// <summary>Tests where the user wins the game before maximum attempts reached</summary>
   [TestMethod]
   public void TestMethod3 () {
      Wordle wordle = new ();
      wordle.RunTest ("GRAPE\nSMILE\nTRAIN\n", "TRAIN", "Output_3.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_3.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_3.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   /// <summary>Tests when the game is in progress</summary>
   [TestMethod]
   public void TestMethod4 () {
      Wordle wordle = new ();
      wordle.RunTest ("CLOUD\nPLANT\nGRAPE\nSMILE\n", "TRAIN", "Output_4.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_4.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_4.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   [TestMethod]
   /// <summary>Tests backspace operation and enter when typing the word</summary>
   public void TestMethod5 () {
      Wordle wordle = new ();
      wordle.RunTest ("BREAD\nCLOUD\nPLANT\nGRA<<RA\nPE\nSMILE\nTRAIN\n", "TRAIN", "Output_5.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_5.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_5.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   [TestMethod]
   /// <summary>Tests backspace and operation and invalid word message when enter is pressed</summary>
   public void TestMethod6 () {
      Wordle wordle = new ();
      wordle.RunTest ("BREAD\nCLOUD\nPLANT\nGRAPE\nSAAAA\n<<<<<TRAIN\n", "TRAIN", "Output_6.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_6.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_6.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   /// <summary>Tests when the game is in progress</summary>
   [TestMethod]
   public void TestMethod7 () {
      Wordle wordle = new ();
      wordle.RunTest ("CLOUD\nPLANT\nGRAPE\nSMILE", "TRAIN", "Output_7.txt");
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