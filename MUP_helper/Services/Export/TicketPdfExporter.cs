using MUP_helper.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MUP_helper.Services.Export;

public static class TicketPdfExporter
{
    // Запасные шрифты нужны для Linux/macOS, где Times New Roman может отсутствовать
    private static readonly string[] FontNames = { "Times New Roman", "Liberation Serif", "Tinos", "DejaVu Serif" };

    public static byte[] Create(IReadOnlyList<ExamTicket> tickets)
    {
        PdfSettings.Apply();

        return Document.Create(container =>
        {
            foreach (var ticket in tickets)
                container.Page(page => ComposePage(page, ticket));
        }).GeneratePdf();
    }

    private static void ComposePage(PageDescriptor page, ExamTicket ticket)
    {
        page.Size(PageSizes.A4);
        page.Margin(2, Unit.Centimetre);
        page.DefaultTextStyle(style => style.FontFamily(FontNames).FontSize(12));

        page.Content().Column(column =>
        {
            column.Spacing(14);

            column.Item().Element(item => Centered(item, ticket.OrganizationName, 12, true));

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Cell().Element(BorderedCell).Column(cell =>
                {
                    cell.Spacing(4);
                    cell.Item().Text("РАССМОТРЕНО").FontSize(11).Bold();
                    cell.Item().PaddingTop(4).Text(ticket.ReviewedBy).FontSize(11);
                    cell.Item().Text(ticket.ProtocolText).FontSize(11);
                    cell.Item().Text(ticket.ReviewDateText).FontSize(11);
                    cell.Item().PaddingTop(10).Text(ticket.ChairmanLine).FontSize(11);
                });

                table.Cell().Element(BorderedCell).Column(cell =>
                {
                    cell.Spacing(4);
                    cell.Item().Element(item => Centered(item, "ЭКЗАМЕНАЦИОННЫЙ БИЛЕТ", 11, true));
                    cell.Item().Element(item => Centered(item, ticket.Discipline, 11, false));
                    cell.Item().Element(item => Centered(item, ticket.Topic, 11, false));
                });

                table.Cell().Element(BorderedCell).Column(cell =>
                {
                    cell.Spacing(4);
                    cell.Item().Text("СОГЛАСОВАНО").FontSize(11).Bold();
                    cell.Item().PaddingTop(4).Text(ticket.ApprovedBy).FontSize(11);
                    cell.Item().Text(ticket.DateText).FontSize(11);
                    cell.Item().PaddingTop(10).Text(ticket.ApproverLine).FontSize(11);
                });
            });

            column.Item().Element(item => Centered(item, $"Билет № {ticket.Number}", 14, true));

            if (ticket.TheoryQuestions.Count > 0)
            {
                column.Item().Text("Теоретические вопросы:").Bold();
                AddQuestions(column, ticket.TheoryQuestions);
            }

            if (ticket.PracticeQuestions.Count > 0)
            {
                column.Item().Text("Практические задания:").Bold();
                AddQuestions(column, ticket.PracticeQuestions);
            }

            column.Item().PaddingTop(26).ShowEntire().Element(item => ComposeSignature(item, ticket));
        });
    }

    private static void AddQuestions(ColumnDescriptor column, IEnumerable<TicketQuestion> questions)
    {
        foreach (var question in questions)
        {
            column.Item().Row(row =>
            {
                row.ConstantItem(26).Text($"{question.Number}.");
                row.RelativeItem().Text(question.Text);
            });
        }
    }

    private static void ComposeSignature(IContainer container, ExamTicket ticket)
    {
        container.Row(row =>
        {
            row.AutoItem().AlignBottom().Text("Преподаватель").Bold();

            row.ConstantItem(12);

            row.ConstantItem(130).Column(column =>
            {
                column.Item().Height(20).BorderBottom(0.75f);
                column.Item().Element(item => Centered(item, "(подпись)", 8, false));
            });

            row.ConstantItem(16);

            row.ConstantItem(190).Column(column =>
            {
                column.Item().Height(20).BorderBottom(0.75f)
                    .AlignBottom().Element(item => Centered(item, ticket.TeacherName, 12, false));
                column.Item().Element(item => Centered(item, "(расшифровка подписи)", 8, false));
            });
        });
    }

    private static IContainer BorderedCell(IContainer container) =>
        container.Border(0.75f).BorderColor(Colors.Black).Padding(5);

    private static void Centered(IContainer container, string text, float size, bool bold)
    {
        container.Text(t =>
        {
            t.AlignCenter();
            var span = t.Span(text).FontSize(size);
            if (bold)
                span.Bold();
        });
    }
}