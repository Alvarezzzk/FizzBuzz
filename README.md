# FizzBuzz 

Консольний застосунок на C#. Кожне третє слово рядка замінюється на
`Fizz`, кожне п'яте — на `Buzz`, кожне п'ятнадцяте — на `FizzBuzz`.

## Структура

```
FizzBuzz.sln
src/FizzBuzzApp/          FizzBuzzDetector.cs, FizzBuzzResult.cs, Program.cs
tests/FizzBuzzApp.Tests/  FizzBuzzDetectorTests.cs (13 тестів, xUnit)
```

## Запуск

```bash
dotnet run --project src/FizzBuzzApp
dotnet run --project src/FizzBuzzApp "one two three four five"
dotnet test
```

## Правила

- Слова розділяються пробілами, табами й переносами рядків.
- Токен вважається словом, лише якщо має хоча б одну букву або цифру, тому
  `--` пропускається і не зсуває нумерацію.
- Розділові знаки — частина слова: `lamb,` і `It's` — це по одному слову.
- Пробіли й переноси рядків зберігаються без змін.
- `Fizz` = 1, `Buzz` = 1, `FizzBuzz` = 1, тому приклад із завдання дає 9.
- `null` → `ArgumentNullException`, довжина не в межах 7–100 →
  `ArgumentException`.

## Примітки

- Логіка FizzBuzz написана вручну: без regex, LINQ, `string.Split` і сторонніх
  бібліотек. Рядок читається посимвольно, тому легко зберегти форматування.
- Приклад із завдання має рівно 100 символів із переносами `\n`; із `\r\n`
  вийшло б 103 і валідація довжини його б не пропустила.
