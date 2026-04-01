using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace TextFileProcessor {
  class Program {
    static void Main(string[] args)
    {
      Dictionary<string, string> errorDictionary;

      string directoryPath;

      string[] fileNames;

      int maxFileCount;
      int fileIndex;

      string currentFilePath;

      string fileContent;

      string fixedContent;

      errorDictionary = new Dictionary<string, string>();
      errorDictionary.Add("привет", "привет");
      errorDictionary.Add("првиет", "привет");
      errorDictionary.Add("пирвет", "привет");
      errorDictionary.Add("здраствуй", "здравствуй");
      errorDictionary.Add("здраствуйте", "здравствуйте");
      errorDictionary.Add("пака", "пока");
      errorDictionary.Add("до свиданья", "до свидания");
      errorDictionary.Add("спс", "спасибо");
      errorDictionary.Add("пж", "пожалуйста");
      errorDictionary.Add("нзч", "не за что");
      errorDictionary.Add("извени", "извини");
      errorDictionary.Add("лан", "ладно");
      errorDictionary.Add("прасти", "прости");
      errorDictionary.Add("ок", "окей");
      errorDictionary.Add("понят", "понятно");
      errorDictionary.Add("крута", "круто");
      errorDictionary.Add("интересна", "интересно");
      errorDictionary.Add("багг", "баг");
      errorDictionary.Add("кодд", "коде");
      errorDictionary.Add("сервир", "сервер");
      errorDictionary.Add("мыш", "мышка");
      errorDictionary.Add("клаватура", "клавиатура");
      errorDictionary.Add("моник", "монитор");
      errorDictionary.Add("микро", "микрофон");

      Console.Write("Enter directory path: ");
      directoryPath = Console.ReadLine();

      if (!Directory.Exists(directoryPath))
      {
        Console.WriteLine("Directory does not exist!");
        return;
      }

      fileNames = Directory.GetFiles(directoryPath, "*.txt");
      maxFileCount = fileNames.Length;

      if (maxFileCount == 0)
      {
        Console.WriteLine("No .txt files found in the directory!");
        return;
      }

      Console.WriteLine($"Found {maxFileCount} file(s)");
      Console.WriteLine();

      for (fileIndex = 0; fileIndex < maxFileCount; ++fileIndex)
      {
        currentFilePath = fileNames[fileIndex];

        Console.WriteLine($"Processing: {currentFilePath}");

        try
        {
          fileContent = File.ReadAllText(currentFilePath);
        }
        catch (Exception exception)
        {
          Console.WriteLine($"  Cannot read file: {exception.Message}");
          continue;
        }

        fixedContent = fileContent;

        fixedContent = FixSpellingErrors(fixedContent, errorDictionary);

        fixedContent = FixPhoneNumbers(fixedContent);

        try
        {
          File.WriteAllText(currentFilePath, fixedContent);
          Console.WriteLine("  Done!");
        }
        catch (Exception exception)
        {
          Console.WriteLine($"  Cannot write file: {exception.Message}");
          continue;
        }

        Console.WriteLine();
      }

      Console.WriteLine("All files processed successfully!");
      Console.WriteLine("Press any key to exit...");
      Console.ReadKey();
    }

    static string FixSpellingErrors(string text, Dictionary<string, string> dictionary)
    {
      string result;
      string wrongWord;
      string correctWord;

      result = text;

      foreach (KeyValuePair<string, string> pair in dictionary)
      {
        wrongWord = pair.Key;
        correctWord = pair.Value;

        result = result.Replace(wrongWord, correctWord);
      }

      return result;
    }

    static string FixPhoneNumbers(string text)
    {
      string phonePattern;
      string phoneReplacement;
      string formattedText;

      phonePattern = @"\((\d{3})\)\s*(\d{3})-(\d{2})-(\d{2})";
      phoneReplacement = "+380 $1 $2 $3 $4";

      formattedText = Regex.Replace(text, phonePattern, phoneReplacement);

      return formattedText;
    }
  }
}