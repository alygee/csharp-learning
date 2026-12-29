using System.Text.Json;

namespace ReadingTracker;

internal static class Program
{
    private static void Main()
    {
        try
        {
            ReadingLog log = new(Path.Combine(Directory.GetCurrentDirectory(), "books.json"));
            log.BookAdded += (_, book) => Console.WriteLine($"Добавлено: {book.Title} — {book.Author}");
            Run(log);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            Console.Error.WriteLine($"Не удалось открыть или сохранить журнал: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    private static void Run(ReadingLog log)
    {
        while (true)
        {
            Console.WriteLine("\n1 — Добавить прочитанную книгу\n2 — Показать книги\n0 — Выход");
            Console.Write("Выбор: ");

            switch (Console.ReadLine())
            {
                case "1":
                    string? title = ReadRequired("Название: ");
                    if (title is null) return;
                    string? author = ReadRequired("Автор: ");
                    if (author is null) return;
                    log.AddBook(title, author);
                    break;
                case "2":
                    if (log.Books.Count == 0)
                    {
                        Console.WriteLine("Пока нет прочитанных книг.");
                    }
                    else
                    {
                        foreach (ReadBook book in log.Books)
                        {
                            Console.WriteLine($"{book.FinishedOn:dd.MM.yyyy} — {book.Title} — {book.Author}");
                        }
                    }
                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }

    private static string? ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();
            if (value is null) return null;
            if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
            Console.WriteLine("Поле не может быть пустым.");
        }
    }
}
