using Avalonia.Controls;
using MUP_helper.Services;
using MUP_helper.ViewModels;

namespace MUP_helper.Views;

public partial class MainWindow : Window
{
    private bool _closeConfirmed;

    public MainWindow() : this(new MainViewModel())
    {
    }

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    /// <summary>
    /// Билеты нигде не хранятся, кроме памяти программы, поэтому при выходе
    /// спрашиваем подтверждение, если хотя бы один билет создан.
    /// </summary>
    protected override async void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);

        if (_closeConfirmed
            || e.CloseReason == WindowCloseReason.OSShutdown
            || DataContext is not MainViewModel viewModel
            || viewModel.TicketsPage.Tickets.Count == 0)
        {
            return;
        }

        // Отмену нужно выставить до первого await.
        e.Cancel = true;

        var confirmed = await MessageDialog.ConfirmAsync(
            this,
            "Выход из программы",
            "Созданные билеты не сохраняются в программе и пропадут после выхода. " +
            "Если вы ещё не экспортировали их, сделайте это сейчас.\n\nТочно хотите выйти?",
            "Выйти",
            "Остаться");

        if (!confirmed)
            return;

        _closeConfirmed = true;
        Close();
    }
}
