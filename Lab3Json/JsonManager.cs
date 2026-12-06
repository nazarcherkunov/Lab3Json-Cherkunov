using System.Text.Encodings.Web;
using System.Text.Json;

namespace Lab3Json;

public class BookItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Category { get; set; } = "";
    public int Year { get; set; }
    public int Pages { get; set; }
    public string Description { get; set; } = "";
}

public static class JsonManager
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static List<BookItem> Load(string path)
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<BookItem>>(json, Options) ?? new List<BookItem>();
    }

    public static void Save(string path, List<BookItem> books)
    {
        string json = JsonSerializer.Serialize(books, Options);
        File.WriteAllText(path, json);
    }

    // Пошук з використанням LINQ за 3 критеріями: назва, автор, категорія
    public static List<BookItem> Search(List<BookItem> books, string title, string author, string category)
    {
        var query = books.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(b => b.Title.Contains(title.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(author))
            query = query.Where(b => b.Author.Contains(author.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(b => b.Category.Contains(category.Trim(), StringComparison.OrdinalIgnoreCase));

        return query.OrderBy(b => b.Id).ToList();
    }
}