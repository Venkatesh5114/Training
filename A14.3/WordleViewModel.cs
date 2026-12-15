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
            UpdateMessage (mWordleGame.UpdateWordState (CorrectGuess.ToString ()));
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

   void UpdateMessage (EGameState wordState) {
      switch (wordState) {
         case EGameState.CorrectWord:
            Message = ($"You guessed the word in {mWordleGame.Row} tries", EGameState);
            IsGameOver = true;
            break;
         case EGameState.InvalidWord:
            Message = ($"{CorrectGuess} is not a word", ConsoleColor.Yellow); break;
         case EGameState.AttemptsExhausted:
            Message = ($"Sorry - the word was {CorrectGuess}", ConsoleColor.Red);
            IsGameOver = true;
            break;
         default:
            Message = ("", default); break;
      }
   }


   readonly Wordle.WordleGame mWordleGame;
}