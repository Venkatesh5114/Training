// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Wordle.cs
// Implements the Wordle game by handling user input, word validation and result display.
// ------------------------------------------------------------------------------------------------

using System.Reflection;
using System.Text;
using static System.Console;

#region class Wordle ------------------------------------------------------------------------------
public class Wordle {
   #region Constructor ----------------------------------------------
   /// <summary>Initializes the game with the supplied word list and target word</summary>
   public Wordle () {
      mSelectWords = ReadWordList ("guess.txt");
      mValidWords = [.. ReadWordList ("Validate.txt").Concat (mSelectWords)];
   }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Runs the Wordle game until the word is guessed or attempts are exhausted</summary>
   public void Run () {
      mWindowWidth = WindowWidth;
      Display ();
      string word = SelectWord ();
      while (true) {
         if (mWindowWidth != WindowWidth) {
            Clear ();
            mWindowWidth = WindowWidth;
            Display ();
         }
         string guess = ReadGuess ();
         EState state = UpdateState (guess, word);
         switch (state) {
            case EState.Valid: Display (); break;
            case EState.Invalid:
               PrintMessage ($"{guess} is not a valid word", ConsoleColor.Yellow);
               break;
            case EState.Correct:
               Display ();
               PrintMessage ($"You guessed the word {word}!", ConsoleColor.Green);
               return;
            case EState.AttemptsExhausted:
               Display ();
               PrintMessage ($"The word was {word}", ConsoleColor.Red);
               return;
         }
      }
   }

   /// <summary>Runs the Wordle game with predefined user inputs and records the game output to a file</summary>
   public void RunTest (string testWord, string secretWord, string filename) {
      mFilePath = Path.Combine (mFilePath, filename);
      if (File.Exists (mFilePath)) File.Delete (mFilePath);
      WriteOutput ();
      int index = 0;
      while (index < testWord.Length) {
         string word = ReadWord (ref index, testWord);
         EState state = UpdateState (word, secretWord);
         if (word == "") return;
         switch (state) {
            case EState.Valid: WriteOutput (); break;
            case EState.Invalid:
               File.AppendAllText (mFilePath, $"\n[{word} is not a valid word]\n");
               break;
            case EState.Correct:
               WriteOutput ();
               File.AppendAllText (mFilePath, $"\n{{You guessed the word {secretWord}!}}");
               return;
            case EState.AttemptsExhausted:
               WriteOutput ();
               File.AppendAllText (mFilePath, $"\n(The word was {secretWord})");
               return;
         }
      }
   }
   #endregion

   #region Implementation -------------------------------------------
   // Displays the game board and updates the on-screen keyboard
   void Display () {
      int gamePosition = (mWindowWidth - WORDSIZE * SPACEPERLETTER) / 2 - 1;
      CursorTop = 0;
      for (int i = 0; i < ATTEMPTS; i++) {
         CursorLeft = gamePosition;
         for (int j = 0; j < WORDSIZE; j++) {
            int position = i * WORDSIZE + j;
            if (mLetters[position].letter != default) {
               var (c, color) = mLetters[position];
               DisplayLetter (c, color);
            } else Write (mDot);
         }
         WriteLine ();
      }
      int keyPosition = (mWindowWidth - KEYPERROW * SPACEPERLETTER) / 2;
      CursorLeft = keyPosition - SPACEPERLETTER;
      WriteLine (mSeperatorLine);
      CursorLeft = keyPosition;
      for (int i = 0; i < 26; i++) {
         char c = (char)('A' + i);
         DisplayLetter (c, mKeyColor.TryGetValue (c, out ConsoleColor color) ? color
                                                                             : ConsoleColor.White);
         if ((i + 1) % KEYPERROW == 0) { WriteLine (); CursorLeft = keyPosition; }
      }
   }

   // Displays a character in the specified foreground color
   void DisplayLetter (char c, ConsoleColor color) {
      ForegroundColor = color;
      Write ($" {c} ");
      ResetColor ();
   }

   // Accepts keyboard input and constructs a five-letter word guess
   string ReadGuess () {
      bool isPrevValid = mPosition == mRow * WORDSIZE;
      int cursorPos = (mWindowWidth + (isPrevValid ? -WORDSIZE : WORDSIZE) * SPACEPERLETTER) / 2 - 1;
      SetCursorPosition (cursorPos, mRow);
      if (isPrevValid) Write (mCircle);
      while (true) {
         var key = ReadKey (true);
         int wordLength = mPosition - mRow * WORDSIZE;
         if (mPrintMessage) {
            EraseMessage ();
            SetCursorPosition (cursorPos, mRow);
            mPrintMessage = false;
         }
         switch (key.Key) {
            case ConsoleKey.Backspace or ConsoleKey.LeftArrow when wordLength > 0:
               mLetters[mPosition--] = default;
               cursorPos -= SPACEPERLETTER;
               CursorLeft = cursorPos;
               Write (mCircle);
               if (--wordLength < WORDSIZE - 1) Write (mDot);
               CursorLeft = cursorPos;
               break;
            case ConsoleKey.Enter when wordLength == WORDSIZE:
               return new string ([.. mLetters.Skip (mRow * WORDSIZE).Take (WORDSIZE).Select (a => a.letter)]);
            default:
               if (char.IsLetter (key.KeyChar) && wordLength < WORDSIZE) {
                  char c = char.ToUpper (key.KeyChar);
                  CursorLeft = cursorPos;
                  Write ($" {c} ");
                  mLetters[mPosition++] = new (c, ConsoleColor.White);
                  cursorPos += SPACEPERLETTER;
                  if (++wordLength < WORDSIZE) Write (mCircle);
               }
               break;
         }
      }
   }

   // Selects a random word from the available words
   string SelectWord () => mSelectWords[Random.Shared.Next (mSelectWords.Length)];

   // Displays a centered message in the specified foreground color
   void PrintMessage (string message, ConsoleColor color) {
      int RowPosition = (mWindowWidth - message.Length) / 2;
      SetCursorPosition (RowPosition, MESSAGEROW);
      ForegroundColor = color;
      WriteLine (message);
      ResetColor ();
      mPrintMessage = true;
   }

   // Clears the message displayed on the console
   void EraseMessage () {
      SetCursorPosition (0, MESSAGEROW);
      Write (new string (' ', mWindowWidth));
   }

   // Validates the guess, evaluates letter positions, and updates their colors
   EState UpdateState (string guess, string word) {
      if (mValidWords.Contains (guess)) {
         // Stores the positions of letters already matched in the target word.
         HashSet<int> matchedPositions = [];
         // Identify letters that match at the correct positions
         for (int index = 0; index < WORDSIZE; index++) {
            char ch = guess[index];
            if (ch == word[index]) {
               matchedPositions.Add (index);
               mLetters[mRow * WORDSIZE + index].color = ConsoleColor.Green;
               UpdateKeyColor (ch, ConsoleColor.Green);
            }
         }
         // Identify letters present in the word but at incorrect positions
         for (int i = 0; i < WORDSIZE; i++) {
            char guessChar = guess[i];
            int position = mRow * WORDSIZE + i;
            for (int j = 0; j < WORDSIZE; j++) {
               char wordChar = word[j];
               if (guessChar == wordChar) {
                  if (i != j && !matchedPositions.Contains (j)) {
                     mLetters[position].color = ConsoleColor.Blue;
                     UpdateKeyColor (guessChar, ConsoleColor.Blue);
                     matchedPositions.Add (j);
                     break;
                  }
               }
            }
            // Assigns the guessed character and updates its key color if the position is empty
            if (mLetters[position].color is not (ConsoleColor.Green or ConsoleColor.Blue)) {
               mLetters[position].color = ConsoleColor.DarkGray;
               UpdateKeyColor (guessChar, ConsoleColor.DarkGray);
            }
         }
         mRow++;
      } else return EState.Invalid;
      if (guess == word) return EState.Correct;
      if (mRow == ATTEMPTS) return EState.AttemptsExhausted;
      return EState.Valid;
   }

   // Updates the keyboard color based on the highest priority color
   void UpdateKeyColor (char c, ConsoleColor color) {
      if (!mKeyColor.TryGetValue (c, out ConsoleColor keyColor) || keyColor is ConsoleColor.Blue
                                                                && color is ConsoleColor.Green)
         mKeyColor[c] = color;
   }

   // Reads words from the specified embedded text file and returns them as an array
   string[] ReadWordList (string name) {
      var assembly = Assembly.GetExecutingAssembly ();
      var resourceName = assembly.GetManifestResourceNames ()
         .First (resourse => resourse.EndsWith (name));
      using var stream = assembly.GetManifestResourceStream (resourceName)!;
      using var reader = new StreamReader (stream);
      string[] words = reader.ReadToEnd ()
                             .Split (["\r\n", "\r", "\n"], StringSplitOptions.RemoveEmptyEntries);
      return words;
   }

   #region Test Implementation --------------------------------------
   // Writes the current game state and keyboard colors to the output file
   void WriteOutput () {
      StringBuilder output = new ();
      for (int i = 0; i < ATTEMPTS; i++) {
         output.Append ("   ");
         for (int j = 0; j < WORDSIZE; j++) {
            int position = i * WORDSIZE + j;
            if (mLetters[position].letter != default) {
               var (c, color) = mLetters[position];
               output.Append (WriteLetter (c, color));
            } else if (i == mRow && j % 5 == 0) output.Append (mCircle);
            else output.Append (mDot);
         }
         output.AppendLine ();
      }
      output.AppendLine (mSeperatorLine);
      for (int i = 0; i < 26; i++) {
         char c = (char)('A' + i);
         output.Append (WriteLetter (c, mKeyColor.TryGetValue (c, out ConsoleColor color) ? color
                                                                            : ConsoleColor.White));
         if ((i + 1) % KEYPERROW == 0) output.AppendLine ();
      }
      output.AppendLine ();
      File.AppendAllText (mFilePath, output.ToString ());
   }

   // Returns a character formatted according to its assigned color
   string WriteLetter (char letter, ConsoleColor color) {
      return color switch {
         ConsoleColor.Green => $"{{{letter}}}",
         ConsoleColor.Blue => $"[{letter}]",
         ConsoleColor.DarkGray => $"({letter})",
         _ => $" {letter} ",
      };
   }

   // Processes user input to form a word, handling backspace and enter
   string ReadWord (ref int index, string words) {
      int wordLength = mPosition - mRow * WORDSIZE;
      while (index < words.Length) {
         var key = ConvertToKey (words[index++]);
         switch (key) {
            case ConsoleKey.Backspace when wordLength > 0:
               mPosition--;
               if (wordLength-- < WORDSIZE)
                  (mLetters[mPosition], mLetters[mPosition + 1]) = (mLetters[mPosition + 1], default);
               else mLetters[mPosition] = new (mCursor, ConsoleColor.White);
               WriteOutput ();
               break;
            case ConsoleKey.Enter when wordLength == WORDSIZE:
               return new string ([.. mLetters.Skip (mRow * WORDSIZE).Take (WORDSIZE).Select (a => a.letter)]);
            default:
               char c = (char)key;
               if (c >= 'A' && c <= 'Z' && wordLength < WORDSIZE) {
                  if (++wordLength < WORDSIZE)
                     (mLetters[mPosition], mLetters[++mPosition]) = (new (c, ConsoleColor.White), new (mCursor, ConsoleColor.White));
                  else mLetters[mPosition++] = new (c, ConsoleColor.White);
                  WriteOutput ();
               }
               break;
         }
      }
      return "";
   }

   // Converts an input character into its corresponding console key
   ConsoleKey ConvertToKey (char ch) {
      if (ch is '\n') return ConsoleKey.Enter;
      else if (ch is '<') return ConsoleKey.Backspace;
      else return (ConsoleKey)(char.ToUpper (ch));
   }
   #endregion
   #endregion

   #region Private Data ---------------------------------------------
   LetterColor[] mLetters = new LetterColor[ATTEMPTS * WORDSIZE];
   Dictionary<char, ConsoleColor> mKeyColor = [];
   HashSet<string> mValidWords;
   string[] mSelectWords;
   int mRow = 0;
   int mPosition = 0;
   int mWindowWidth = 0;
   char mCursor = '◌';
   string mFilePath = Path.GetFullPath (@"..\..\..\..\A14.2\", AppContext.BaseDirectory);
   string mSeperatorLine = new ('-', 25);
   string mCircle = " ◌ ";
   string mDot = " \u00b7 ";
   bool mPrintMessage = false;
   #endregion

   #region Constants ------------------------------------------------
   const int KEYPERROW = 7;
   const int ATTEMPTS = 6;
   const int WORDSIZE = 5;
   const int MESSAGEROW = 12;
   const int SPACEPERLETTER = 3;
   #endregion
}
#endregion

#region Struct LetterColor ------------------------------------------
/// <summary>Stores a character and its associated display color</summary>
record struct LetterColor (char letter, ConsoleColor color);
#endregion

#region Enum EState -------------------------------------------------
enum EState {
   Valid,               // Guess is valid but does not match the target word
   Invalid,             // Guess is not present in the word list
   Correct,             // Guess matches the target word
   AttemptsExhausted    // Maximum number of attempts has been reached
}
#endregion