namespace Lab3Json;

public class EditBookPage : ContentPage
{
    private readonly int _id;
    private readonly Action<BookItem> _onSave;

    private readonly Entry _titleEntry = new() { Placeholder = "Назва книги" };
    private readonly Entry _authorEntry = new() { Placeholder = "Автор" };
    private readonly Entry _categoryEntry = new() { Placeholder = "Категорія" };
    private readonly Entry _yearEntry = new() { Placeholder = "Рік видання", Keyboard = Keyboard.Numeric };
    private readonly Entry _pagesEntry = new() { Placeholder = "Кількість сторінок", Keyboard = Keyboard.Numeric };
    private readonly Editor _descEditor = new() { Placeholder = "Короткий опис", HeightRequest = 80 };

    public EditBookPage(BookItem? book, int id, Action<BookItem> onSave)
    {
        _id = id;
        _onSave = onSave;

        if (book != null)
        {
            _titleEntry.Text = book.Title;
            _authorEntry.Text = book.Author;
            _categoryEntry.Text = book.Category;
            _yearEntry.Text = book.Year.ToString();
            _pagesEntry.Text = book.Pages.ToString();
            _descEditor.Text = book.Description;
        }

        var saveBtn = new Button { Text = "Зберегти", BackgroundColor = Color.FromArgb("#2E7D32"), TextColor = Colors.White };
        saveBtn.Clicked += Save_Clicked;

        var cancelBtn = new Button { Text = "Скасувати", BackgroundColor = Colors.Gray, TextColor = Colors.White };
        cancelBtn.Clicked += async (_, _) => await Navigation.PopModalAsync();

        Content = new VerticalStackLayout
        {
            Padding = 25,
            Spacing = 10,
            MaximumWidthRequest = 450,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Label { Text = book == null ? "Додати книгу" : $"Редагувати книгу (ID: {id})", FontSize = 20, FontAttributes = FontAttributes.Bold },
                _titleEntry,
                _authorEntry,
                _categoryEntry,
                _yearEntry,
                _pagesEntry,
                _descEditor,
                new HorizontalStackLayout { Spacing = 10, HorizontalOptions = LayoutOptions.End, Children = { cancelBtn, saveBtn } }
            }
        };
    }

    private async void Save_Clicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_titleEntry.Text) || string.IsNullOrWhiteSpace(_authorEntry.Text))
        {
            await DisplayAlertAsync("Помилка", "Введіть хоча б назву та автора!", "OK");
            return;
        }

        int.TryParse(_yearEntry.Text, out int year);
        int.TryParse(_pagesEntry.Text, out int pages);

        var result = new BookItem
        {
            Id = _id,
            Title = _titleEntry.Text.Trim(),
            Author = _authorEntry.Text.Trim(),
            Category = _categoryEntry.Text?.Trim() ?? "",
            Year = year,
            Pages = pages,
            Description = _descEditor.Text?.Trim() ?? ""
        };

        _onSave(result);
        await Navigation.PopModalAsync();
    }
}


public class AboutPage : ContentPage
{
    public AboutPage()
    {
        var closeBtn = new Button { Text = "Закрити", HorizontalOptions = LayoutOptions.End };
        closeBtn.Clicked += async (_, _) => await Navigation.PopModalAsync();

        Content = new VerticalStackLayout
        {
            Padding = 25,
            Spacing = 10,
            MaximumWidthRequest = 450,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Label { Text = "Про програму", FontSize = 22, FontAttributes = FontAttributes.Bold },
                new Label { Text = "ПІБ: Черкунов Назар Олександрович", FontSize = 15 },
                new Label { Text = "Курс: 2", FontSize = 15 },
                new Label { Text = "Група: К-28", FontSize = 15 },
                new Label { Text = "Рік: 2026", FontSize = 15 },
                new Label { Text = "Опис: Диспетчер для роботи з JSON-файлами (відкриття, редагування, видалення, LINQ-пошук за 3 критеріями та збереження).", FontSize = 14, TextColor = Colors.Gray },
                closeBtn
            }
        };
    }
}