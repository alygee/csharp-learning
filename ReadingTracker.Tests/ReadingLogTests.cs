using ReadingTracker;
using Xunit;

namespace ReadingTracker.Tests;

public sealed class ReadingLogTests
{
    [Fact]
    public void AddBook_SavesBookAndRaisesEvent()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);

        try
        {
            string path = Path.Combine(directory, "books.json");
            ReadingLog log = new(path);
            ReadBook? observed = null;
            int notifications = 0;
            log.BookAdded += (_, book) =>
            {
                Assert.True(File.Exists(path));
                observed = book;
                notifications++;
            };

            log.AddBook("  Мастер и Маргарита  ", "  Михаил Булгаков  ");

            ReadBook saved = Assert.Single(new ReadingLog(path).Books);
            Assert.Equal(1, notifications);
            Assert.Equal(saved, observed);
            Assert.Equal("Мастер и Маргарита", saved.Title);
            Assert.Equal("Михаил Булгаков", saved.Author);
            Assert.Equal(DateOnly.FromDateTime(DateTime.Today), saved.FinishedOn);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void InvalidBookFile_IsRejectedWithoutOverwritingIt()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);

        try
        {
            string path = Path.Combine(directory, "books.json");
            File.WriteAllText(path, "[null]");

            Assert.Throws<InvalidDataException>(() => new ReadingLog(path));
            Assert.Equal("[null]", File.ReadAllText(path));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
