// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordBank.cs
// Handles Wordle word lists, randomly selects a secret word, and validates user input.
// ------------------------------------------------------------------------------------------------

using System.Reflection;
using Wordle;

#region class WordBank ----------------------------------------------------------------------------
public class WordBank {
   #region Constructor ----------------------------------------------
   /// <summary>Loads words list from the given text files</summary>
   public WordBank (string secretWordList, string validWordList) {
      mSecretWordList = ReadWordList (secretWordList);
      mValidWordList = [..ReadWordList (validWordList).Concat(mSecretWordList)];
   }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Randomly selects a word from the secret word list.</summary>
   public string SelectRandomWord () => mSecretWordList[Random.Shared.Next (mSecretWordList.Length)];

   /// <summary>Checks whether the given word exists in the collection of valid words</summary>
   public bool IsValid (string word) => mValidWordList.Contains (word);
   #endregion

   #region Implementation -------------------------------------------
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
   #endregion

   #region Private data ---------------------------------------------
   readonly string[] mSecretWordList;
   readonly HashSet<string> mValidWordList;
   #endregion
}
#endregion