using Wordle;

namespace A14._3;

class Program {
   static void Main () {
      Console.CursorVisible = false;
      WordBank wordBank = new ("guess.txt", "Validate.txt");
      WordleGame wordleGame = new (wordBank);
      WordleViewModel wordleViewModel = new (wordleGame);
      WordleDisplay wordleDisplay = new (wordleViewModel);
      wordleDisplay.Run ();
      Console.CursorVisible = true;
   }
}
