using Avalonia.Controls;
using Avalonia.Interactivity;
using MUP_helper.Models;
using MUP_helper.Services;
using MUP_helper.ViewModels;

namespace MUP_helper.Views.Pages;

public partial class TicketsView : UserControl
{
    public TicketsView()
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
        if (DataContext is not TicketsViewModel viewModel || viewModel.SelectedTicket is null)
            return;

        var exportAll = this.FindControl<CheckBox>("ExportAllCheckBox")?.IsChecked == true;

        var tickets = exportAll
            ? viewModel.Tickets.ToList()
            : new List<ExamTicket> { viewModel.SelectedTicket };

        await ExportService.ExportTicketsAsync(this, tickets, format);
    }
}