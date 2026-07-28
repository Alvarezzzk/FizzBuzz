using System;
using Xunit;

namespace FizzBuzzApp.Tests {
  public class FizzBuzzDetectorTests {
    private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

    [Fact]
    public void GetOverlappings_ExampleFromTask_ReturnsExpectedStringAndCount() {
      string input =
          "Mary had a little lamb\n"
          + "Little lamb, little lamb\n"
          + "Mary had a little lamb\n"
          + "It's fleece was white as snow";
      string expectedOutput =
          "Mary had Fizz little Buzz\n"
          + "Fizz lamb, little Fizz\n"
          + "Buzz had Fizz little lamb\n"
          + "FizzBuzz fleece was Fizz as Buzz";

      FizzBuzzResult result = _detector.GetOverlappings(input);

      Assert.Equal(expectedOutput, result.OutputString);
      Assert.Equal(9, result.Count);
    }

    [Fact]
    public void GetOverlappings_EveryThirdWord_IsReplacedWithFizz() {
      FizzBuzzResult result = _detector.GetOverlappings("a b c d");

      Assert.Equal("a b Fizz d", result.OutputString);
      Assert.Equal(1, result.Count);
    }

    [Fact]
    public void GetOverlappings_EveryFifthWord_IsReplacedWithBuzz() {
      FizzBuzzResult result = _detector.GetOverlappings("1 2 3 4 5");

      Assert.Equal("1 2 Fizz 4 Buzz", result.OutputString);
      Assert.Equal(2, result.Count);
    }

    // FizzBuzz рахується як одне слово, тобто 1, а не 2.
    [Fact]
    public void GetOverlappings_FifteenthWord_IsReplacedWithFizzBuzz() {
      FizzBuzzResult result = _detector.GetOverlappings("a b c d e f g h i j k l m n o");

      Assert.Equal("a b Fizz d Buzz Fizz g h Fizz Buzz k Fizz m n FizzBuzz", result.OutputString);
      Assert.Equal(7, result.Count);
    }

    // Токен "--" не слово, тому нумерація не зсувається.
    [Fact]
    public void GetOverlappings_TokenWithoutLettersAndDigits_IsSkipped() {
      FizzBuzzResult result = _detector.GetOverlappings("one -- two three four");

      Assert.Equal("one -- two Fizz four", result.OutputString);
      Assert.Equal(1, result.Count);
    }

    [Fact]
    public void GetOverlappings_WordsWithPunctuation_AreProcessedAsSingleWords() {
      FizzBuzzResult result = _detector.GetOverlappings("hi, there, mary, jane");

      Assert.Equal("hi, there, Fizz jane", result.OutputString);
      Assert.Equal(1, result.Count);
    }

    [Fact]
    public void GetOverlappings_TextWithLineBreaksAndDoubleSpaces_KeepsFormatting() {
      FizzBuzzResult result = _detector.GetOverlappings("one  two three\nfour five six");

      Assert.Equal("one  two Fizz\nfour Buzz Fizz", result.OutputString);
      Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetOverlappings_TextWithLeadingAndTrailingSpaces_KeepsThem() {
      FizzBuzzResult result = _detector.GetOverlappings("  a b c  ");

      Assert.Equal("  a b Fizz  ", result.OutputString);
      Assert.Equal(1, result.Count);
    }

    [Fact]
    public void GetOverlappings_LessThanThreeWords_ReturnsSameString() {
      FizzBuzzResult result = _detector.GetOverlappings("hello world");

      Assert.Equal("hello world", result.OutputString);
      Assert.Equal(0, result.Count);
    }

    [Fact]
    public void GetOverlappings_NullInput_ThrowsArgumentNullException() {
      Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("a b c")]
    public void GetOverlappings_TooShortInput_ThrowsArgumentException(string input) {
      Assert.Throws<ArgumentException>(() => _detector.GetOverlappings(input));
    }

    [Fact]
    public void GetOverlappings_TooLongInput_ThrowsArgumentException() {
      string input = new string('a', 101);

      Assert.Throws<ArgumentException>(() => _detector.GetOverlappings(input));
    }

    // Межові довжини 7 і 100 мають бути дозволені.
    [Fact]
    public void GetOverlappings_BorderLengths_AreAllowed() {
      FizzBuzzResult shortest = _detector.GetOverlappings("a b c d");
      FizzBuzzResult longest = _detector.GetOverlappings(new string('a', 100));

      Assert.Equal(1, shortest.Count);
      Assert.Equal(0, longest.Count);
    }
  }
}
