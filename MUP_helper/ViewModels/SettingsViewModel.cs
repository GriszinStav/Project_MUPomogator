using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;
using MUP_helper.Models;

namespace MUP_helper.ViewModels;

public sealed class SettingsViewModel : BaseViewModel
{
    public static ThemeVariant BlueprintVariant { get; } = new("Blueprint", ThemeVariant.Dark);

    private ThemeOption _selectedTheme;

    public SettingsViewModel()
    {
        ThemeOptions = new[]
        {
            new ThemeOption(
                "Светлая",
                "Светлый фон, тёмное боковое меню",
                ThemeVariant.Light,
                new SolidColorBrush(Color.Parse("#F1F3F6")),
                new SolidColorBrush(Color.Parse("#2563EB"))),
            new ThemeOption(
                "Тёмная",
                "Графитовый фон, мягкий контраст",
                ThemeVariant.Dark,
                new SolidColorBrush(Color.Parse("#12161C")),
                new SolidColorBrush(Color.Parse("#4C8DF6"))),
            new ThemeOption(
                "Чертёж",
                "Белый текст на синих оттенках",
                BlueprintVariant,
                new SolidColorBrush(Color.Parse("#0E2A59")),
                new SolidColorBrush(Color.Parse("#5AB0FF")))
        };

        _selectedTheme = ThemeOptions[0];

        IncreaseTheoryCommand = new RelayCommand(
            () => SetLimits(TicketLimits.MaxTheory + 1, TicketLimits.MaxPractice),
            () => TicketLimits.MaxTheory < TicketLimits.MaxTheoryCeiling);
        DecreaseTheoryCommand = new RelayCommand(
            () => SetLimits(TicketLimits.MaxTheory - 1, TicketLimits.MaxPractice),
            () => TicketLimits.MaxTheory > TicketLimits.MinTheory);
        IncreasePracticeCommand = new RelayCommand(
            () => SetLimits(TicketLimits.MaxTheory, TicketLimits.MaxPractice + 1),
            () => TicketLimits.MaxPractice < TicketLimits.MaxPracticeCeiling);
        DecreasePracticeCommand = new RelayCommand(
            () => SetLimits(TicketLimits.MaxTheory, TicketLimits.MaxPractice - 1),
            () => TicketLimits.MaxPractice > TicketLimits.MinPractice);

        TicketLimits.Changed += OnLimitsChanged;
    }

    public decimal MinTheoryQuestions => TicketLimits.MinTheory;
    public decimal MinPracticeQuestions => TicketLimits.MinPractice;
    public decimal TheoryCeiling => TicketLimits.MaxTheoryCeiling;
    public decimal PracticeCeiling => TicketLimits.MaxPracticeCeiling;

    /// <summary>Максимум теоретических вопросов в билете (значение можно вписать или менять кнопками).</summary>
    public decimal? MaxTheoryQuestions
    {
        get => TicketLimits.MaxTheory;
        set
        {
            if (value is { } number)
                SetLimits((int)Math.Round(number), TicketLimits.MaxPractice);

            // Пустое или недопустимое значение: показываем то, что реально действует.
            OnPropertyChanged();
        }
    }

    /// <summary>Максимум практических заданий в билете.</summary>
    public decimal? MaxPracticeQuestions
    {
        get => TicketLimits.MaxPractice;
        set
        {
            if (value is { } number)
                SetLimits(TicketLimits.MaxTheory, (int)Math.Round(number));

            OnPropertyChanged();
        }
    }

    public RelayCommand IncreaseTheoryCommand { get; }
    public RelayCommand DecreaseTheoryCommand { get; }
    public RelayCommand IncreasePracticeCommand { get; }
    public RelayCommand DecreasePracticeCommand { get; }

    private static void SetLimits(int maxTheory, int maxPractice) =>
        TicketLimits.Set(maxTheory, maxPractice);

    private void OnLimitsChanged()
    {
        OnPropertyChanged(nameof(MaxTheoryQuestions));
        OnPropertyChanged(nameof(MaxPracticeQuestions));

        IncreaseTheoryCommand.NotifyCanExecuteChanged();
        DecreaseTheoryCommand.NotifyCanExecuteChanged();
        IncreasePracticeCommand.NotifyCanExecuteChanged();
        DecreasePracticeCommand.NotifyCanExecuteChanged();
    }

    public IReadOnlyList<ThemeOption> ThemeOptions { get; }

    public ThemeOption SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (!SetProperty(ref _selectedTheme, value))
                return;

            if (Application.Current is not null)
                Application.Current.RequestedThemeVariant = value.Variant;
        }
    }
}