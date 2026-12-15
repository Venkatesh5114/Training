using System.Reflection.Metadata.Ecma335;
using System.Text;
using Wordle;

class WordleViewModel {
   public WordleViewModel (WordleGame wordleGame) {
      mWordleGame = wordleGame;
   }

   public StringBuilder CorrectGuess { get; private set; } = new ();
   public (string message, EGameState state) Message { get; private set; } = ("", default);
   public bool IsGameOver { get; private set; }

   public void UpdateKeyInfo (ConsoleKeyInfo key) {
      switch (key.Key) {
         case ConsoleKey.Enter when CorrectGuess.Length == 5:
            UpdateMessageandGameState (mWordleGame.UpdateWordState (CorrectGuess.ToString ()));
            CorrectGuess.Clear ();
            break;
         case ConsoleKey.Backspace when CorrectGuess.Length > 0:
            CorrectGuess.Remove (CorrectGuess.Length - 1, 1); break;
         default:
            char ch = key.KeyChar;
            if (char.IsAsciiLetter (ch)) CorrectGuess.Append (ch);
            break;
      }
   }
   public LetterAndState ReturnLetterState (int pos) => mWordleGame.Letters[pos];
   public ELetterState ReturnKeyState(char c) => mWordleGame.KeyState.TryGetValue (c, out var state) ? state : ELetterState.NotEvaluated;

   void UpdateMessageandGameState (EGameState wordState) {
      switch (wordState) {
         case EGameState.CorrectWord:
            Message = ($"You guessed the word in {mWordleGame.Row} tries", EGameState.CorrectWord);
            IsGameOver = true;
            break;
         case EGameState.InvalidWord:
            Message = ($"{CorrectGuess} is not a word", EGameState.InvalidWord); break;
         case EGameState.AttemptsExhausted:
            Message = ($"Sorry - the word was {CorrectGuess}", EGameState.AttemptsExhausted);
            IsGameOver = true;
            break;
         case EGameState.ValidWord:
            Message = ("", EGameState.ValidWord); break;
      }
   }


   readonly Wordle.WordleGame mWordleGame;
}