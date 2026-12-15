using System.Diagnostics;
using System.Threading.Tasks.Sources;
using Wordle;
using static System.Console;

class WordleDisplay {
   public WordleDisplay (WordleViewModel wordleViewModel) {
      mWordleViewModel = wordleViewModel;
   }

   public void Run () {
      Display ();
      while (!mWordleViewModel.IsGameOver) {
         mWordleViewModel.UpdateKeyInfo (ReadKey ());
         Display ();
      }
   }
   void Display () {
      int gamePosition = (WindowWidth - WORDSIZE * SPACEPERLETTER) / 2 - 1;
      CursorTop = 0;
      bool cursorPrinted = false;
      for (int i = 0; i < ATTEMPTS; i++) {
         CursorLeft = gamePosition;
         for (int j = 0; j < WORDSIZE; j++) {
            int position = i * WORDSIZE + j;
            var (letter, letterState) = mWordleViewModel.ReturnLetterState (position);
            if (letter != default) DisplayText ($" {letter} ", UpdateColor (letterState));
            else if (mWordleViewModel.CorrectGuess.Length > j) Write ($" {mWordleViewModel.CorrectGuess[j]} ");
            else if (!cursorPrinted) { Write ($" {mCursor} "); cursorPrinted = true; } else Write ($" {mDot} ");
         }
         WriteLine ();
      }
      int keyPosition = (WindowWidth - KEYPERROW * SPACEPERLETTER) / 2;
      CursorLeft = keyPosition - SPACEPERLETTER;
      WriteLine (mSeperatorLine);
      CursorLeft = keyPosition;
      for (int i = 0; i < 26; i++) {
         char c = (char)('A' + i);
         DisplayText ($" {c} ", UpdateColor (mWordleViewModel.ReturnKeyState (c)));
         if ((i + 1) % KEYPERROW == 0) { WriteLine (); CursorLeft = keyPosition; }
      }
      var (message, state) = mWordleViewModel.Message;
      DisplayText (message, UpdateColor (state));
   }

   void DisplayText (string text, ConsoleColor color) {
      ForegroundColor = color;
      Write (text);
      ResetColor ();
   }

   ConsoleColor UpdateColor (ELetterState state) => state switch {
      ELetterState.CorrectPosition => ConsoleColor.Green,
      ELetterState.IncorrectPosition => ConsoleColor.Blue,
      ELetterState.NotInWord => ConsoleColor.DarkGray,
      _ => ConsoleColor.White,
   };

   ConsoleColor UpdateColor (EGameState state) => state switch {
      EGameState.CorrectWord => ConsoleColor.Green,
      EGameState.InvalidWord => ConsoleColor.Yellow,
      EGameState.AttemptsExhausted => ConsoleColor.Red,
      _ => ConsoleColor.White,
   };

   string mSeperatorLine = new ('-', 25);
   readonly char mCursor = '◌';
   readonly char mDot = '\u00b7';
   readonly WordleViewModel mWordleViewModel;

   const int KEYPERROW = 7;
   const int ATTEMPTS = 6;
   const int WORDSIZE = 5;
   const int MESSAGEROW = 12;
   const int SPACEPERLETTER = 3;
}