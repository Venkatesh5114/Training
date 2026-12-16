using System.Data;

namespace Wordle;

#region class Wordle ------------------------------------------------------------------------------
public class WordleGame {
   public WordleGame (WordBank wordBank, string? secretWord = null) {
      mValidWords = wordBank.ValidWordList;
      mSecretWord = secretWord == null ? wordBank.SelectWord () : secretWord;
   }

   public string SecretWord => mSecretWord;
   public LetterAndState[] Letters => mLetters;
   public Dictionary<char, ELetterState> KeyState => mKeyState;
   public int Row { get; private set; } = 0;
   public EGameState UpdateWordState (string guess) {
      if (mValidWords.Contains (guess)) {
         Evaluate (guess, mSecretWord);
         Row++;
      } else return EGameState.InvalidWord;
      if (guess == mSecretWord) return EGameState.CorrectWord;
      if (Row == ATTEMPTS) return EGameState.AttemptsExhausted;
      return EGameState.ValidWord;
   }

   void Evaluate (string guess, string word) {
      // Stores the positions of letters already matched in the target word.
      HashSet<int> matchedPositions = [];
      // Identify letters that match at the correct positions
      for (int index = 0; index < WORDSIZE; index++) {
         char ch = guess[index];
         if (ch == word[index]) {
            matchedPositions.Add (index);
            mLetters[Row * WORDSIZE + index] = new (ch, ELetterState.CorrectPosition);
            UpdateKeyState (ch, ELetterState.CorrectPosition);
         }
      }
      // Identify letters present in the word but at incorrect positions
      for (int i = 0; i < WORDSIZE; i++) {
         char guessChar = guess[i];
         int position = Row * WORDSIZE + i;
         for (int j = 0; j < WORDSIZE; j++) {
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

   void UpdateKeyState (char c, ELetterState state) {
      if (!mKeyState.TryGetValue (c, out ELetterState keyState) || keyState is ELetterState.IncorrectPosition
                                                                && state is ELetterState.CorrectPosition)
         mKeyState[c] = state;
   }

   #region Private data --------------------------------------------
   readonly HashSet<string> mValidWords;
   readonly Dictionary<char, ELetterState> mKeyState = [];
   readonly LetterAndState[] mLetters = new LetterAndState[ATTEMPTS * WORDSIZE];
   readonly string mSecretWord;
   #endregion

   #region Constants -----------------------------------------------
   public const int WORDSIZE = 5;
   public const int ATTEMPTS = 6;
   #endregion

}
#endregion

#region struct LetterAndState ---------------------------------------
public readonly record struct LetterAndState (char Letter, ELetterState LetterState);
#endregion

#region enum ELetterState -------------------------------------------
public enum ELetterState {
   NotEvaluated,
   CorrectPosition,
   IncorrectPosition,
   NotInWord
}
#endregion

#region enum EWordState ---------------------------------------------
public enum EGameState {
   NotEvaluated,
   ValidWord,
   InvalidWord,
   CorrectWord,
   AttemptsExhausted
}
#endregion