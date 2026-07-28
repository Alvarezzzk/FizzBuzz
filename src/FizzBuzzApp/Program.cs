using System;

namespace FizzBuzzApp {
  /// <summary>Консольний запуск: текст можна передати аргументом.</summary>
  public class Program {
    // Приклад із завдання. Переноси саме "\n": з "\r\n" було б 103 символи.
    private const string DemoText =
        "Mary had a little lamb\n"
        + "Little lamb, little lamb\n"
        + "Mary had a little lamb\n"
        + "It's fleece was white as snow";

    public static void Main(string[] args) {
      string input = args.Length > 0 ? string.Join(" ", args) : DemoText;

      Console.WriteLine("input string:");
      Console.WriteLine(input);
      Console.WriteLine();

      try {
        FizzBuzzDetector detector = new FizzBuzzDetector();
        FizzBuzzResult result = detector.GetOverlappings(input);
        Console.WriteLine(result);
      } catch (ArgumentException exception) {
        Console.WriteLine("Input is not correct: " + exception.Message);
      }
    }
  }
}
