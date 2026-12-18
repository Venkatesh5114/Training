using System.Text;
using Wordle;

public class WordleViewModel {
   public WordleViewModel (WordleGame wordleGame) {
      mWordleGame = wordleGame;
   }

   public StringBuilder Guess { get; private set; } = new ();
   public (string message, EGameState state) Message { get; private set; } = ("", EGameState.None);
   public bool IsGameOver { get; private set; }
   public int Row => mWordleGame.Row;
   public int MaxAttempts => WordleGame.MaxAttempts;
   public int WordSize => WordleGame.WordSize;

   public void UpdateKeyInfo (ConsoleKeyInfo key) {
      Message = ("", EGameState.None);
      switch (key.Key) {
         case ConsoleKey.Enter when Guess.Length == WordSize:
            UpdateMessageandGameState (mWordleGame.UpdateWordState (Guess.ToString ()));
            break;
         case ConsoleKey.Backspace when Guess.Length > 0:
            Guess.Remove (Guess.Length - 1, 1); break;
         default:
            char ch = key.KeyChar;
            if (char.IsAsciiLetter (ch) && Guess.Length < WordSize) Guess.Append (char.ToUpper (ch));
            break;
      }
   }
   public (char letter, ELetterState letterState) LetterAndState (int pos) {
      if (pos < mWordleGame.Row * WordSize) {
         var (letter, letterState) = mWordleGame.ReturnLetterState (pos);
         return (letter, letterState);
      }
      else if (Guess.Length > pos - mWordleGame.Row * WordSize)
         return (Guess[pos - mWordleGame.Row * WordSize], ELetterState.None);
      else if()
   }
   void UpdateMessageandGameState (EGameState wordState) {
      switch (wordState) {
         case EGameState.CorrectWord:
            Guess.Clear ();
            Message = ($"You guessed the word in {mWordleGame.Row} tries", EGameState.CorrectWord);
            IsGameOver = true;
            break;
         case EGameState.InvalidWord:
            Message = ($"{Guess} is not a word", EGameState.InvalidWord); break;
         case EGameState.AttemptsExhausted:
            Message = ($"Sorry - the word was {mWordleGame.SecretWord}", EGameState.AttemptsExhausted);
            IsGameOver = true;
            break;
         case EGameState.ValidWord:
            Guess.Clear ();
            Message = ("", EGameState.ValidWord); break;
      }
   }

   readonly WordleGame mWordleGame;
}