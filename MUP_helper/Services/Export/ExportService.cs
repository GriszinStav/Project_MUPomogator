using Avalonia;
using Avalonia.Controls;
using MUP_helper.Models;
using MUP_helper.Services.Export;

namespace MUP_helper.Services;

public enum ExportFormat
{
    Word,
    Pdf
}

public static class ExportService
{
    public static Task ExportTicketsAsync(
        Visual anchor,
        IReadOnlyList<ExamTicket> tickets,
        ExportFormat format)
    {
        if (tickets.Count == 0)
            return Task.CompletedTask;

        var first = tickets[0];
        var name = tickets.Count == 1
            ? $"Билет №{first.Number} {first.Discipline}"
            : $"Билеты {first.Discipline}";

        return RunAsync(anchor, name, format, () => format == ExportFormat.Word
            ? TicketWordExporter.Create(tickets)
            : TicketPdfExporter.Create(tickets));
    }

    public static Task ExportStatementAsync(
        Visual anchor,
        ExamStatement statement,
        ExportFormat format)
    {
        var name = $"Ведомость {statement.GroupName} {statement.Discipline}";

        return RunAsync(anchor, name, format, () => format == ExportFormat.Word
            ? StatementWordExporter.Create(statement)
            : StatementPdfExporter.Create(statement));
    }

    private static async Task RunAsync(
        Visual anchor,
        string suggestedName,
        ExportFormat format,
        Func<byte[]> create)
    {
        var topLevel = TopLevel.GetTopLevel(anchor);
        var owner = topLevel as Window;

        try
        {
            var data = await Task.Run(create);
            var isWord = format == ExportFormat.Word;

            var path = await FileSaveService.SaveAsync(
                topLevel,
                isWord ? "Сохранить документ Word" : "Сохранить документ PDF",
                suggestedName,
                isWord ? "docx" : "pdf",
                isWord ? "Документ Word" : "Документ PDF",
                data);

            if (path is not null)
                await MessageDialog.ShowAsync(owner, "Экспорт завершён", $"Файл сохранён:\n{path}");
        }
        catch (Exception exception)
        {
            await MessageDialog.ShowAsync(owner, "Не удалось сохранить файл", exception.Message);
        }
    }
}