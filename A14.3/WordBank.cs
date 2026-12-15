using Wordle;

class WordBank {
   public WordBank (string secretWordList, string validWordList) {
      mFileName1 = secretWordList;
      mFileName2 = validWordList;
   }

   public string[] SecretWordList => File.ReadAllLines (mFileName1);
   public HashSet<string> ValidWordList => [.. File.ReadAllLines (mFileName2).Concat (SecretWordList)];
   public string SelectWord () => SecretWordList[Random.Shared.Next (SecretWordList.Length)];
   readonly string mFileName1, mFileName2;
}