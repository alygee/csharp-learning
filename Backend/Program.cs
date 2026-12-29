using System.Text.Json;

namespace Backend;

internal static class Program
{
    private static void Main(string[] args)
    {
        ReadingLog log;
        try
        {
            log = new ReadingLog(Path.Combine(Directory.GetCurrentDirectory(), "books.json"));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            Console.Error.WriteLine($"Не удалось открыть журнал: {ex.Message}");
            Environment.ExitCode = 1;
            return;
        }

        WebApplication app = WebApplication.CreateBuilder(args).Build();
        log.BookAdded += (_, book) => app.Logger.LogInformation("Добавлено: {Title} — {Author}", book.Title, book.Author);

        app.MapGet("/books", () => log.Books);
        app.MapPost("/books", (AddBookRequest? request) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Author))
            {
                return Results.BadRequest("Название и автор обязательны.");
            }

            return Results.Json(log.AddBook(request.Title, request.Author), statusCode: StatusCodes.Status201Created);
        });

        app.Run();
    }
}

internal sealed record AddBookRequest(string? Title, string? Author);
