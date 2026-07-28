using System;
using System.Text;

namespace FizzBuzzApp {
  /// <summary>
  /// Замінює кожне третє слово на Fizz, кожне п'яте на Buzz,
  /// а кожне п'ятнадцяте на FizzBuzz.
  /// </summary>
  public class FizzBuzzDetector {
    private const int MinInputLength = 7;
    private const int MaxInputLength = 100;
    private const int FizzStep = 3;
    private const int BuzzStep = 5;
    private const string FizzWord = "Fizz";
    private const string BuzzWord = "Buzz";
    private const string FizzBuzzWord = "FizzBuzz";

    /// <summary>Обробляє рядок і повертає новий текст разом з кількістю замін.</summary>
    public FizzBuzzResult GetOverlappings(string input) {
      ValidateInput(input);

      StringBuilder output = new StringBuilder();
      int wordNumber = 0;
      int count = 0;
      int index = 0;

      while (index < input.Length) {
        // Пробіли просто копіюємо.
        if (IsWhitespace(input[index])) {
          output.Append(input[index]);
          index++;
          continue;
        }

        // Читаємо один токен до наступного пробілу.
        int tokenStart = index;
        while (index < input.Length && !IsWhitespace(input[index])) {
          index++;
        }
        string token = input.Substring(tokenStart, index - tokenStart);

        // Токен без букв і цифр словом не рахується.
        if (!ContainsAlphanumericChar(token)) {
          output.Append(token);
          continue;
        }

        wordNumber++;
        string replacement = GetReplacementFor(wordNumber);
        if (replacement == null) {
          output.Append(token);
        } else {
          output.Append(replacement);
          count++;
        }
      }

      return new FizzBuzzResult(output.ToString(), count);
    }

    private static void ValidateInput(string input) {
      if (input == null) {
        throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
      }

      if (input.Length < MinInputLength || input.Length > MaxInputLength) {
        throw new ArgumentException(
            "Length of the input string must be between " + MinInputLength + " and "
                + MaxInputLength + " characters, but it is " + input.Length + ".",
            nameof(input));
      }
    }

    // Повертає слово для заміни або null, якщо слово залишається без змін.
    private static string GetReplacementFor(int wordNumber) {
      bool isFizz = wordNumber % FizzStep == 0;
      bool isBuzz = wordNumber % BuzzStep == 0;

      if (isFizz && isBuzz) {
        return FizzBuzzWord;
      }

      if (isFizz) {
        return FizzWord;
      }

      if (isBuzz) {
        return BuzzWord;
      }

      return null;
    }

    private static bool ContainsAlphanumericChar(string token) {
      for (int i = 0; i < token.Length; i++) {
        if (IsAlphanumeric(token[i])) {
          return true;
        }
      }

      return false;
    }

    private static bool IsAlphanumeric(char symbol) {
      if (symbol >= 'a' && symbol <= 'z') {
        return true;
      }

      if (symbol >= 'A' && symbol <= 'Z') {
        return true;
      }

      if (symbol >= '0' && symbol <= '9') {
        return true;
      }

      // Літери інших алфавітів (кирилиця, польська тощо).
      return symbol > 127 && char.IsLetterOrDigit(symbol);
    }

    private static bool IsWhitespace(char symbol) {
      return symbol == ' ' || symbol == '\t' || symbol == '\n' || symbol == '\r';
    }
  }
}
