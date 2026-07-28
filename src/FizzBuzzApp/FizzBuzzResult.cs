using System;

namespace FizzBuzzApp {
  /// <summary>Результат обробки: готовий рядок і кількість замінених слів.</summary>
  public class FizzBuzzResult {
    public FizzBuzzResult(string outputString, int count) {
      OutputString = outputString;
      Count = count;
    }

    /// <summary>Рядок із заміненими словами.</summary>
    public string OutputString { get; }

    /// <summary>Кількість слів Fizz, Buzz і FizzBuzz.</summary>
    public int Count { get; }

    public override string ToString() {
      return "output string:" + Environment.NewLine
          + OutputString + Environment.NewLine
          + "count: " + Count;
    }
  }
}
