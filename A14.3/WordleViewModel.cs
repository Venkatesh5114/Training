using System.Text;
using Wordle;

public class WordleViewModel {
   public WordleViewModel (WordleGame wordleGame) {
      mWordleGame = wordleGame;
   }

   public StringBuilder CorrectGuess { get; private set; } = new ();
   public (string message, EGameState state) Message { get; private set; } = ("", EGameState.NotEvaluated);
   public bool IsGameOver { get; private set; }
   public int Row => mWordleGame.Row;

   public void UpdateKeyInfo (ConsoleKeyInfo key) {
      Message = ("", EGameState.NotEvaluated);
      switch (key.Key) {
         case ConsoleKey.Enter when CorrectGuess.Length == 5:
            UpdateMessageandGameState (mWordleGame.UpdateWordState (CorrectGuess.ToString ()));
            break;
         case ConsoleKey.Backspace when CorrectGuess.Length > 0:
            CorrectGuess.Remove (CorrectGuess.Length - 1, 1); break;
         default:
            char ch = key.KeyChar;
            if (char.IsAsciiLetter (ch) && CorrectGuess.Length < 5) CorrectGuess.Append (char.ToUpper (ch));
            break;
      }
   }
   public LetterAndState ReturnLetterState (int pos) => mWordleGame.Letters[pos];
   public ELetterState ReturnKeyState (char c) => mWordleGame.KeyState.TryGetValue (c, out var state) ? state : ELetterState.NotEvaluated;
   void UpdateMessageandGameState (EGameState wordState) {
      switch (wordState) {
         case EGameState.CorrectWord:
            CorrectGuess.Clear ();
            Message = ($"You guessed the word in {mWordleGame.Row} tries", EGameState.CorrectWord);
            IsGameOver = true;
            break;
         case EGameState.InvalidWord:
            Message = ($"{CorrectGuess} is not a word", EGameState.InvalidWord); break;
         case EGameState.AttemptsExhausted:
            Message = ($"Sorry - the word was {mWordleGame.SecretWord}", EGameState.AttemptsExhausted);
            IsGameOver = true;
            break;
         case EGameState.ValidWord:
            CorrectGuess.Clear ();
            Message = ("", EGameState.ValidWord); break;
      }
   }


   readonly WordleGame mWordleGame;
}