using Avalonia.Controls;
using Avalonia.Interactivity;
using MUP_helper.Services;
using MUP_helper.ViewModels;

namespace MUP_helper.Views.Pages;

public partial class StatementsView : UserControl
{
    public StatementsView()
    {
        InitializeComponent();
    }

    private async void ExportWord_Click(object? sender, RoutedEventArgs e)
    {
        await ExportAsync(ExportFormat.Word);
    }

    private async void ExportPdf_Click(object? sender, RoutedEventArgs e)
    {
        await ExportAsync(ExportFormat.Pdf);
    }

    private async Task ExportAsync(ExportFormat format)
    {
        if (DataContext is not StatementsViewModel viewModel || viewModel.SelectedStatement is null)
            return;

        await ExportService.ExportStatementAsync(this, viewModel.SelectedStatement, format);
    }
}