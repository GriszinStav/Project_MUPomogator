using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using MUP_helper.Models;
using MUP_helper.ViewModels;

namespace MUP_helper.Services.Storage;

/// <summary>
/// Связывает справочники и настройки с базой (билеты и ведомости не хранятся): загружает их при запуске, следит за изменениями
/// и сохраняет через секунду после последней правки, а также при закрытии программы.
/// </summary>
public sealed class DataStore
{
    private const string ThemeKey = "theme";
    private const string MaxTheoryKey = "max_theory_questions";
    private const string MaxPracticeKey = "max_practice_questions";

    private readonly MainViewModel _viewModel;
    private readonly AppDatabase _database;
    private readonly DispatcherTimer _timer;

    private bool _enabled;
    private bool _dirty;
    private string _lastReport = "";

    public DataStore(MainViewModel viewModel, AppDatabase? database = null)
    {
        _viewModel = viewModel;
        _database = database ?? new AppDatabase();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => SaveNow();
    }

    /// <summary>
    /// Открывает базу и загружает данные. Возвращает текст ошибки, если базу открыть не удалось;
    /// в этом случае сохранение отключается, чтобы не затереть файл.
    /// </summary>
    public string? Start()
    {
        AppSnapshot? snapshot;

        try
        {
            _database.Initialize();
            snapshot = _database.Load();

            if (snapshot is not null)
                Apply(snapshot);
        }
        catch (Exception exception)
        {
            _enabled = false;
            return $"{exception.Message}\n\nФайл базы данных:\n{_database.FilePath}\n\n" +
                   "Работа продолжится, но изменения в этом сеансе сохраняться не будут.";
        }

        _enabled = true;
        Attach();

        // Первый запуск: сохраняем данные по умолчанию, чтобы база была заполнена.
        if (snapshot is null)
            MarkDirty();

        return null;
    }

    /// <summary>Сохраняет данные немедленно, если с прошлого сохранения что-то менялось.</summary>
    public void SaveNow(bool report = true)
    {
        _timer.Stop();

        if (!_enabled || !_dirty)
            return;

        try
        {
            var warnings = _database.Save(Capture());
            _dirty = false;

            if (report)
                Report(warnings.Count == 0 ? "" : FormatWarnings(warnings));
        }
        catch (Exception exception)
        {
            // _dirty остаётся true: следующая правка или закрытие программы повторят попытку.
            if (report)
                Report($"Не удалось сохранить данные: {exception.Message}");
        }
    }

    private AppSnapshot Capture()
    {
        var data = _viewModel.Data;

        var settings = new Dictionary<string, string>
        {
            [ThemeKey] = _viewModel.SettingsPage.SelectedTheme.Title,
            [MaxTheoryKey] = TicketLimits.MaxTheory.ToString(CultureInfo.InvariantCulture),
            [MaxPracticeKey] = TicketLimits.MaxPractice.ToString(CultureInfo.InvariantCulture)
        };

        return new AppSnapshot(
            data.Groups.ToList(),
            data.Students.ToList(),
            data.Disciplines.ToList(),
            data.Teachers.ToList(),
            settings);
    }

    private void Apply(AppSnapshot snapshot)
    {
        var data = _viewModel.Data;

        Replace(data.Groups, snapshot.Groups);
        Replace(data.Students, snapshot.Students);
        Replace(data.Disciplines, snapshot.Disciplines);
        Replace(data.Teachers, snapshot.Teachers);

        TicketLimits.Set(
            ReadInt(snapshot.Settings, MaxTheoryKey, TicketLimits.MaxTheory),
            ReadInt(snapshot.Settings, MaxPracticeKey, TicketLimits.MaxPractice));

        if (snapshot.Settings.TryGetValue(ThemeKey, out var themeTitle))
        {
            // Тема «Blueprint» переименована в «Чертёж»: понимаем и старое сохранённое название.
            if (themeTitle == "Blueprint")
                themeTitle = "Чертёж";

            var theme = _viewModel.SettingsPage.ThemeOptions.FirstOrDefault(option => option.Title == themeTitle);
            if (theme is not null)
                _viewModel.SettingsPage.SelectedTheme = theme;
        }
    }

    private static int ReadInt(IReadOnlyDictionary<string, string> settings, string key, int fallback) =>
        settings.TryGetValue(key, out var text)
        && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : fallback;

    private static void Replace<T>(ObservableCollection<T> target, IEnumerable<T> items)
    {
        target.Clear();

        foreach (var item in items)
            target.Add(item);
    }

    private void Attach()
    {
        var data = _viewModel.Data;

        Watch(data.Groups);
        Watch(data.Students);
        Watch(data.Disciplines);
        Watch(data.Teachers);

        _viewModel.SettingsPage.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(SettingsViewModel.SelectedTheme)
                or nameof(SettingsViewModel.MaxTheoryQuestions)
                or nameof(SettingsViewModel.MaxPracticeQuestions))
                MarkDirty();
        };
    }

    /// <summary>Подписывается на изменения коллекции и всех её элементов.</summary>
    private void Watch<T>(ObservableCollection<T> list, Action<T>? onAdded = null)
        where T : INotifyPropertyChanged
    {
        void Subscribe(T item)
        {
            item.PropertyChanged += OnItemChanged;
            onAdded?.Invoke(item);
        }

        foreach (var item in list)
            Subscribe(item);

        list.CollectionChanged += (_, e) =>
        {
            if (e.Action != NotifyCollectionChangedAction.Reset)
            {
                if (e.OldItems is not null)
                    foreach (var item in e.OldItems.OfType<T>())
                        item.PropertyChanged -= OnItemChanged;

                if (e.NewItems is not null)
                    foreach (var item in e.NewItems.OfType<T>())
                        Subscribe(item);
            }

            MarkDirty();
        };
    }

    private void OnItemChanged(object? sender, PropertyChangedEventArgs e) => MarkDirty();

    private void MarkDirty()
    {
        if (!_enabled)
            return;

        _dirty = true;

        // Каждая правка сдвигает сохранение: пишем, когда пользователь на секунду замолчал.
        _timer.Stop();
        _timer.Start();
    }

    private static string FormatWarnings(IReadOnlyList<string> warnings)
    {
        const int limit = 5;

        var text = string.Join("\n", warnings.Take(limit).Select(warning => "• " + warning));

        if (warnings.Count > limit)
            text += $"\n… и ещё {warnings.Count - limit}.";

        return text + "\n\nИсправьте повторяющиеся значения — остальные данные сохранены.";
    }

    /// <summary>Показывает сообщение один раз, пока текст не изменится.</summary>
    private void Report(string message)
    {
        if (message == _lastReport)
            return;

        _lastReport = message;

        if (message.Length == 0)
            return;

        var owner = (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        _ = MessageDialog.ShowAsync(owner, "Данные сохранены не полностью", message);
    }
}
