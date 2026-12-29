using System.Text.Json;

namespace ReadingTracker;

public sealed class ReadingLog
{
    private readonly string _path;
    private readonly List<ReadBook> _books;

    public ReadingLog(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        this._path = path;
        this._books = File.Exists(path)
            ? JsonSerializer.Deserialize<List<ReadBook>>(File.ReadAllText(path))
                ?? throw new InvalidDataException("Файл журнала не содержит список книг.")
            : new List<ReadBook>();

        if (this._books.Any(book => book is null ||
            string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author)))
        {
            throw new InvalidDataException("Файл журнала содержит некорректную книгу.");
        }
    }

    public event EventHandler<ReadBook>? BookAdded;

    public IReadOnlyList<ReadBook> Books => this._books.AsReadOnly();

    public void AddBook(string title, string author)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(author);

        ReadBook book = new(title.Trim(), author.Trim(), DateOnly.FromDateTime(DateTime.Today));
        List<ReadBook> updated = new(this._books) { book };

        // shortcut: Одновременный запуск не поддерживается, добавить блокировку при многопользовательской работе.
        string temporaryPath = this._path + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(updated));
        File.Move(temporaryPath, this._path, true);

        this._books.Add(book);
        this.BookAdded?.Invoke(this, book);
    }
}
