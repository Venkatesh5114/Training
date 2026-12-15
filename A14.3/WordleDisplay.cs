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
      for (int i = 0; i < ATTEMPTS; i++) {
         CursorLeft = gamePosition;
         for (int j = 0; j < WORDSIZE; j++) {
            int position = i * WORDSIZE + j;
            var (letter, letterState) = mWordleViewModel.ReturnLetterState (position);
            if (letter != default) {
               DisplayLetter (letter, UpdateColor (letterState));
            } else Write ($" {mDot} ");
         }
         WriteLine ();
      }
      var (message, state) = mWordleViewModel.Message;
      DisplayMessage (message, UpdateColor (state));

   }
   void DisplayLetter (char c, ConsoleColor color) {
      ForegroundColor = color;
      Write ($" {c} ");
      ResetColor ();
   }

   void DisplayMessage (string message, ConsoleColor color) {
      ForegroundColor = color;
      Write (message);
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


   readonly char mCursor = '◌';
   readonly char mDot = '\u00b7';
   readonly WordleViewModel mWordleViewModel;

   const int KEYPERROW = 7;
   const int ATTEMPTS = 6;
   const int WORDSIZE = 5;
   const int MESSAGEROW = 12;
   const int SPACEPERLETTER = 3;
}