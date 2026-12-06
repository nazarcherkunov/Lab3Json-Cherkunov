namespace Lab3Json;

public partial class MainPage : ContentPage
{
    private List<BookItem> _allBooks = new();
    private List<BookItem> _shownBooks = new();
    private BookItem? _selectedBook;
    private string _filePath = "";

    public MainPage()
    {
        InitializeComponent();
        LoadDefaultFile();
    }

    private void LoadDefaultFile()
    {
        string defPath = Path.Combine(AppContext.BaseDirectory, "books.json");
        if (File.Exists(defPath))
        {
            LoadFromFile(defPath);
        }
    }

    private void LoadFromFile(string path)
    {
        _allBooks = JsonManager.Load(path);
        _filePath = path;
        fileLabel.Text = $"Файл: {path} (записів: {_allBooks.Count})";
        _selectedBook = null;
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        _shownBooks = JsonManager.Search(
            _allBooks,
            titleEntry.Text ?? "",
            authorEntry.Text ?? "",
            categoryEntry.Text ?? "");
        DrawTable();
    }

    private void DrawTable()
    {
        booksGrid.Children.Clear();
        booksGrid.RowDefinitions.Clear();
        booksGrid.ColumnDefinitions.Clear();

        booksGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = 50 });
        booksGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
        booksGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.5, GridUnitType.Star) });
        booksGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.2, GridUnitType.Star) });
        booksGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = 70 });
        booksGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = 90 });

        booksGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        AddHeader("ID", 0);
        AddHeader("Назва", 1);
        AddHeader("Автор", 2);
        AddHeader("Категорія", 3);
        AddHeader("Рік", 4);
        AddHeader("Сторінок", 5);

        for (int i = 0; i < _shownBooks.Count; i++)
        {
            int row = i + 1;
            booksGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var book = _shownBooks[i];
            bool isSelected = _selectedBook != null && _selectedBook.Id == book.Id;
            Color bg = isSelected ? Color.FromArgb("#BBDEFB") : Colors.White;

            AddCell(book.Id.ToString(), row, 0, bg, book);
            AddCell(book.Title, row, 1, bg, book);
            AddCell(book.Author, row, 2, bg, book);
            AddCell(book.Category, row, 3, bg, book);
            AddCell(book.Year.ToString(), row, 4, bg, book);
            AddCell(book.Pages.ToString(), row, 5, bg, book);
        }
    }

    private void AddHeader(string text, int col)
    {
        var cell = new Border
        {
            BackgroundColor = Color.FromArgb("#263238"),
            Padding = new Thickness(8, 6),
            Content = new Label { Text = text, TextColor = Colors.White, FontAttributes = FontAttributes.Bold }
        };
        Grid.SetRow(cell, 0);
        Grid.SetColumn(cell, col);
        booksGrid.Children.Add(cell);
    }

    private void AddCell(string text, int row, int col, Color bg, BookItem book)
    {
        var cell = new Border
        {
            BackgroundColor = bg,
            Stroke = Colors.LightGray,
            Padding = new Thickness(8, 6),
            Content = new Label { Text = text, TextColor = Colors.Black }
        };

        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) =>
        {
            _selectedBook = book;
            DrawTable();
        };
        cell.GestureRecognizers.Add(tap);

        Grid.SetRow(cell, row);
        Grid.SetColumn(cell, col);
        booksGrid.Children.Add(cell);
    }

    private async void OpenJson_Clicked(object sender, EventArgs e)
    {
        var type = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.WinUI, new[] { ".json" } }
        });

        var file = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Оберіть JSON", FileTypes = type });
        if (file != null)
            LoadFromFile(file.FullPath);
    }

    private async void SaveJson_Clicked(object sender, EventArgs e)
    {
        string savePath = string.IsNullOrEmpty(_filePath)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "books_saved.json")
            : _filePath;

        JsonManager.Save(savePath, _allBooks);
        await DisplayAlertAsync("Готово", $"Файл збережено:\n{savePath}", "OK");
    }

    private async void Add_Clicked(object sender, EventArgs e)
    {
        int nextId = _allBooks.Count > 0 ? _allBooks.Max(b => b.Id) + 1 : 1;
        await Navigation.PushModalAsync(new EditBookPage(null, nextId, newBook =>
        {
            _allBooks.Add(newBook);
            ApplyFilter();
        }));
    }

    private async void Edit_Clicked(object sender, EventArgs e)
    {
        if (_selectedBook == null)
        {
            await DisplayAlertAsync("Увага", "Натисни на рядок у таблиці, щоб вибрати книгу.", "OK");
            return;
        }

        await Navigation.PushModalAsync(new EditBookPage(_selectedBook, _selectedBook.Id, updated =>
        {
            int idx = _allBooks.FindIndex(b => b.Id == updated.Id);
            if (idx >= 0) _allBooks[idx] = updated;
            _selectedBook = updated;
            ApplyFilter();
        }));
    }

    private async void Delete_Clicked(object sender, EventArgs e)
    {
        if (_selectedBook == null)
        {
            await DisplayAlertAsync("Увага", "Натисни на рядок у таблиці, щоб вибрати книгу.", "OK");
            return;
        }

        bool ok = await DisplayAlertAsync("Підтвердження", $"Видалити «{_selectedBook.Title}»?", "Так", "Ні");
        if (ok)
        {
            _allBooks.RemoveAll(b => b.Id == _selectedBook.Id);
            _selectedBook = null;
            ApplyFilter();
        }
    }

    private void Search_Clicked(object sender, EventArgs e) => ApplyFilter();

    private void Reset_Clicked(object sender, EventArgs e)
    {
        titleEntry.Text = "";
        authorEntry.Text = "";
        categoryEntry.Text = "";
        ApplyFilter();
    }

    private async void About_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new AboutPage());
    }
}