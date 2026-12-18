// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleGame.cs
// Controls the Wordle game logic, evaluates guesses, and tracks letter and game states
// ------------------------------------------------------------------------------------------------

namespace Wordle;

#region class Wordle ------------------------------------------------------------------------------
public class WordleGame {
   #region Constructor ----------------------------------------------
   /// <summary>Initializes a new game with the given secret word</summary>
   public WordleGame (WordBank wordBank, string secret) {
      mWordBank = wordBank;
      SecretWord = secret;
   }

   /// <summary>Initializes a new game and selects a random secret word</summary>
   public WordleGame (WordBank wordBank) : this (wordBank, wordBank.SelectRandomWord ()) { }
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Gets the current guess row</summary>
   public int Row { get; private set; } = 0;

   /// <summary>Gets the randomly selected secret word</summary>
   public string SecretWord { get; }

   /// <summary>Number of letters in every word</summary>
   public static int WordSize { get; } = 5;

   /// <summary>Maximum number of valid guesses</summary>
   public static int MaxAttempts { get; } = 6;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Checks guess validity, evaluates letter positions, and updates the game state</summary>
   public EGameState UpdateWordState (string guess) {
      if (mWordBank.IsValid (guess)) {
         Evaluate (guess, SecretWord);
         Row++;
      } else return EGameState.InvalidWord;
      if (guess == SecretWord) return EGameState.CorrectWord;
      if (Row == MaxAttempts) return EGameState.AttemptsExhausted;
      return EGameState.ValidWord;
   }

   /// <summary>Returns the letter and its state at the specified position</summary>
   public LetterAndState ReturnLetterState (int pos) => mLetters[pos];

   /// <summary>Returns the current state of the specified keyboard key</summary>
   public ELetterState ReturnKeyState (char c)
      => mKeyState.TryGetValue (c, out var state) ? state : ELetterState.None;
   #endregion

   #region Implementation -------------------------------------------
   //Evaluates each guessed letter and assigns its corresponding state
   void Evaluate (string guess, string word) {
      // Stores the positions of letters already matched in the target word.
      HashSet<int> matchedPositions = [];
      // Identify letters that match at the correct positions
      for (int index = 0; index < WordSize; index++) {
         char ch = guess[index];
         if (ch == word[index]) {
            matchedPositions.Add (index);
            mLetters[Row * WordSize + index] = new (ch, ELetterState.CorrectPosition);
            UpdateKeyState (ch, ELetterState.CorrectPosition);
         }
      }
      // Identify letters present in the word but at incorrect positions
      for (int i = 0; i < WordSize; i++) {
         char guessChar = guess[i];
         int position = Row * WordSize + i;
         for (int j = 0; j < WordSize; j++) {
            char wordChar = word[j];
            if (guessChar == wordChar) {
               if (i != j && !matchedPositions.Contains (j)) {
                  mLetters[position] = new (guessChar, ELetterState.IncorrectPosition);
                  UpdateKeyState (guessChar, ELetterState.IncorrectPosition);
                  matchedPositions.Add (j);
                  break;
               }
            }
         }
         // Assigns the guessed character and updates its key color if the position is empty
         if (mLetters[position].Letter != guessChar) {
            mLetters[position] = new (guessChar, ELetterState.NotInWord);
            UpdateKeyState (guessChar, ELetterState.NotInWord);
         }
      }
   }

   //Updates the keyboard key state based on letter state
   void UpdateKeyState (char c, ELetterState state) {
      if (!mKeyState.TryGetValue (c, out ELetterState keyState) || keyState is ELetterState.IncorrectPosition
                                                                && state is ELetterState.CorrectPosition)
         mKeyState[c] = state;
   }
   #endregion

   #region Private data --------------------------------------------
   readonly WordBank mWordBank;
   readonly Dictionary<char, ELetterState> mKeyState = [];
   readonly LetterAndState[] mLetters = new LetterAndState[MaxAttempts * WordSize];
   #endregion
}
#endregion

#region struct LetterAndState ---------------------------------------
/// <summary>Stores a character and its corresponding letter state</summary>
public readonly record struct LetterAndState (char Letter, ELetterState LetterState);
#endregion

#region enum ELetterState -------------------------------------------
/// <summary>Represents the possible states of a guessed letter</summary>
public enum ELetterState {
   None,
   CorrectPosition,
   IncorrectPosition,
   NotInWord
}
#endregion

#region enum EWordState ---------------------------------------------
public enum EGameState {
   None,
   ValidWord,
   InvalidWord,
   CorrectWord,
   AttemptsExhausted
}
#endregion