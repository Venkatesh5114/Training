// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleDisplay.cs
// Handles Wordle word lists, randomly selects a secret word, and validates user input.
// ------------------------------------------------------------------------------------------------

using System.Text;
using Wordle;
using static System.Console;

class WordleDisplay {
   public WordleDisplay (WordleViewModel wordleViewModel) {
      mWordleViewModel = wordleViewModel;
      mWindowWidth = WindowWidth;
   }

   public void Run () {
      OutputEncoding = new UnicodeEncoding ();
      Display ();
      while (!mWordleViewModel.IsGameOver) {
         mWordleViewModel.UpdateKeyInfo (ReadKey (true));
         if (mMsgPrinted) EraseMessage ();
         Display ();
      }
   }
   void Display () {
      if (mWindowWidth != WindowWidth) {
         Clear ();
         mWindowWidth = WindowWidth;
      }
      int gamePosition = (mWindowWidth - WORDSIZE * SPACEPERLETTER) / 2 - 1;
      CursorTop = 0;
      bool cursorPrinted = false;
      bool guessPrinted = false;
      for (int i = 0; i < mWordleViewModel.MaxAttempts; i++) {
         CursorLeft = gamePosition;
         for (int j = 0; j < mWordleViewModel.WordSize; j++) {
            int position = i * mWordleViewModel.WordSize + j;
            var (letter, letterState) = mWordleViewModel.ReturnLetterState (position);
            if (letter != default) DisplayText ($" {letter} ", UpdateColor (letterState));
            else if (mWordleViewModel.Guess.Length > j && i == mWordleViewModel.Row) {
               Write ($" {mWordleViewModel.Guess[j]} ");
               guessPrinted = true;
            }
            else if (!cursorPrinted) {
               if (!(guessPrinted && j == 0)) Write ($" {mCursor} ");
               else Write ($" {mDot} ");
               cursorPrinted = true;
            }
            else Write ($" {mDot} ");
         }
         WriteLine ();
      }
      int keyPosition = (mWindowWidth - KEYPERROW * SPACEPERLETTER) / 2;
      CursorLeft = keyPosition - SPACEPERLETTER;
      WriteLine (mSeperatorLine);
      CursorLeft = keyPosition;
      for (int i = 0; i < 26; i++) {
         char c = (char)('A' + i);
         DisplayText ($" {c} ", UpdateColor (mWordleViewModel.ReturnKeyState (c)));
         if ((i + 1) % KEYPERROW == 0) { WriteLine (); CursorLeft = keyPosition; }
      }
      var (message, state) = mWordleViewModel.Message;
      if(message != "") {
         int row = (mWindowWidth - message.Length) / 2;
         int col = MESSAGEROW;
         SetCursorPosition (row, col);
         DisplayText (message, UpdateColor (state));
         mMsgPrinted = true;
      }
   }

   void DisplayText (string text, ConsoleColor color) {
      ForegroundColor = color;
      Write (text);
      ResetColor ();
   }

   // Clears the message displayed on the console
   void EraseMessage () {
      SetCursorPosition (0, MESSAGEROW);
      Write (new string (' ', mWindowWidth));
      mMsgPrinted = false;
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
   int mWindowWidth;
   bool mMsgPrinted = false;

   const int KEYPERROW = 7;
   const int ATTEMPTS = 6;
   const int WORDSIZE = 5;
   const int MESSAGEROW = 12;
   const int SPACEPERLETTER = 3;
}