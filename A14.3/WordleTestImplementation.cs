using System.Text;
using Wordle;

public class TestImplementation {
   public TestImplementation (WordleViewModel wordleViewModel) {
      mWordleViewModel = wordleViewModel;
   }

   public void RunTest (string testWord, string filename) {
      mFilePath = Path.Combine (mFilePath, filename);
      if (File.Exists (mFilePath)) File.Delete (mFilePath);
      WriteOutput ();
      while (mIndex < testWord.Length) {
         mWordleViewModel.UpdateKeyInfo (ConvertToKey (testWord[mIndex++]));
         WriteOutput ();
      }
   }

   // Writes the current game state and keyboard colors to the output file
   void WriteOutput () {
      StringBuilder output = new ();
      bool guessPrinted = false;
      bool cursorPrinted = false;
      for (int i = 0; i < ATTEMPTS; i++) {
         output.Append ("   ");
         for (int j = 0; j < WORDSIZE; j++) {
            int position = i * WORDSIZE + j;
            var (letter, letterState) = mWordleViewModel.ReturnLetterState (position);
            if (letter != default) output.Append (UpdateText ($"{letter}", letterState));
            else if (mWordleViewModel.Guess.Length > j && i == mWordleViewModel.Row) {
               output.Append ($" {mWordleViewModel.Guess[j]} ");
               guessPrinted = true;
            } else if (!cursorPrinted) {
               if (!(guessPrinted && j == 0)) output.Append ($" {mCursor} ");
               else output.Append ($" {mDot} ");
               cursorPrinted = true;
            }
            else output.Append ($" {mDot} ");
         }
         output.AppendLine ();
      }
      output.AppendLine (mSeperatorLine);
      for (int i = 0; i < 26; i++) {
         char c = (char)('A' + i);
         output.Append (UpdateText ($"{c}", mWordleViewModel.ReturnKeyState (c)));
         if ((i + 1) % KEYPERROW == 0) output.AppendLine ();
      }
      output.AppendLine ();
      var (message, state) = mWordleViewModel.Message;
      if (message != "") {
         output.AppendLine (UpdateText (message, state));
      }
      File.AppendAllText (mFilePath, output.ToString ());
   }

   string UpdateText (string text, ELetterState state) => state switch {
      ELetterState.CorrectPosition => $"{{{text}}}",
      ELetterState.IncorrectPosition => $"[{text}]",
      ELetterState.NotInWord => $"({text})",
      _ => $" {text} "
   };

   string UpdateText (string text, EGameState state) => state switch {
      EGameState.CorrectWord => $"{{{text}}}",
      EGameState.InvalidWord => $"[{text}]",
      EGameState.AttemptsExhausted => $"({text})",
      _ => $" {text} "
   };

   // Converts a character into a key press: '\n' = Enter, '<' = Backspace, else a letter
   ConsoleKeyInfo ConvertToKey (char ch) {
      var (kc, key) = ch switch {
         '\n' => ('\r', ConsoleKey.Enter),
         '<' => ('\b', ConsoleKey.Backspace),
         _ => (ch, (ConsoleKey)ch)
      };
      return new (kc, key, false, false, false);
   }

   string mSeperatorLine = new ('-', 25);
   string mFilePath = Path.GetFullPath (@"..\..\..\..\A14.3.Test\", AppContext.BaseDirectory);
   readonly char mCursor = '◌';
   readonly char mDot = '\u00b7';
   readonly WordleViewModel mWordleViewModel;
   int mIndex = 0;
   const int KEYPERROW = 7;
   const int ATTEMPTS = 6;
   const int WORDSIZE = 5;
   const int MESSAGEROW = 12;
   const int SPACEPERLETTER = 3;
}