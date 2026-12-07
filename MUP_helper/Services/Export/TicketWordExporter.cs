using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using MUP_helper.Models;

namespace MUP_helper.Services.Export;

public static class TicketWordExporter
{
    public static byte[] Create(IReadOnlyList<ExamTicket> tickets)
    {
        using var stream = new MemoryStream();

        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            var mainPart = document.AddMainDocumentPart();
            var body = new Body();

            for (var i = 0; i < tickets.Count; i++)
                AppendTicket(body, tickets[i], i > 0);

            body.Append(new Paragraph());
            body.Append(WordHelpers.Section());

            mainPart.Document = new Document(body);
            mainPart.Document.Save();
        }

        return stream.ToArray();
    }

    private static void AppendQuestions(Body body, IEnumerable<TicketQuestion> questions)
    {
        foreach (var question in questions)
        {
            var content = new[]
            {
                WordHelpers.MakeRun($"{question.Number}."),
                new Run(new TabChar()),
                WordHelpers.MakeRun(question.Text)
            };

            body.Append(WordHelpers.Para(
                content,
                after: 8,
                indent: new Indentation { Left = "425", Hanging = "425" }));
        }
    }

    private static void AppendTicket(Body body, ExamTicket ticket, bool pageBreak)
    {
        body.Append(WordHelpers.SimplePara(
            ticket.OrganizationName, 12, true, JustificationValues.Center, after: 12, pageBreakBefore: pageBreak));

        var widths = new[] { 3212, 3213, 3213 };

        var headerRow = WordHelpers.Row(new[]
        {
            WordHelpers.Cell(widths[0], new[]
            {
                WordHelpers.SimplePara("РАССМОТРЕНО", 11, true, null, 3, 8),
                WordHelpers.SimplePara(ticket.ReviewedBy, 11, after: 2),
                WordHelpers.SimplePara(ticket.ProtocolText, 11, after: 2),
                WordHelpers.SimplePara(ticket.ReviewDateText, 11, after: 14),
                WordHelpers.SimplePara(ticket.ChairmanLine, 11, after: 3)
            }, vAlign: TableVerticalAlignmentValues.Top),
            WordHelpers.Cell(widths[1], new[]
            {
                WordHelpers.SimplePara("ЭКЗАМЕНАЦИОННЫЙ БИЛЕТ", 11, true, JustificationValues.Center, 3, 4),
                WordHelpers.SimplePara(ticket.Discipline, 11, false, JustificationValues.Center, 0, 4),
                WordHelpers.SimplePara(ticket.Topic, 11, false, JustificationValues.Center, 0, 3)
            }, vAlign: TableVerticalAlignmentValues.Top),
            WordHelpers.Cell(widths[2], new[]
            {
                WordHelpers.SimplePara("СОГЛАСОВАНО", 11, true, null, 3, 8),
                WordHelpers.SimplePara(ticket.ApprovedBy, 11, after: 2),
                WordHelpers.SimplePara(ticket.DateText, 11, after: 14),
                WordHelpers.SimplePara(ticket.ApproverLine, 11, after: 3)
            }, vAlign: TableVerticalAlignmentValues.Top)
        });

        body.Append(WordHelpers.MakeTable(widths, true, new[] { headerRow }));

        body.Append(WordHelpers.SimplePara(
            $"Билет № {ticket.Number}", 14, true, JustificationValues.Center, 14, 14));

        if (ticket.TheoryQuestions.Count > 0)
        {
            body.Append(WordHelpers.SimplePara("Теоретические вопросы:", 12, true, after: 8));
            AppendQuestions(body, ticket.TheoryQuestions);
        }

        if (ticket.PracticeQuestions.Count > 0)
        {
            body.Append(WordHelpers.SimplePara("Практические задания:", 12, true, before: 4, after: 8));
            AppendQuestions(body, ticket.PracticeQuestions);
        }

        body.Append(WordHelpers.SimplePara("", 12, before: 40));

        var signatureWidths = new[] { 1900, 2400, 300, 3400 };

        var lineRow = WordHelpers.Row(new[]
        {
            WordHelpers.Cell(signatureWidths[0],
                new[] { WordHelpers.SimplePara("Преподаватель", 12, true) },
                vAlign: TableVerticalAlignmentValues.Bottom),
            WordHelpers.Cell(signatureWidths[1], new[] { WordHelpers.SimplePara("") },
                bottomBorder: true),
            WordHelpers.Cell(signatureWidths[2], new[] { WordHelpers.SimplePara("") }),
            WordHelpers.Cell(signatureWidths[3],
                new[] { WordHelpers.SimplePara(ticket.TeacherName, 12, false, JustificationValues.Center) },
                bottomBorder: true,
                vAlign: TableVerticalAlignmentValues.Bottom)
        }, 400);

        var labelRow = WordHelpers.Row(new[]
        {
            WordHelpers.Cell(signatureWidths[0], new[] { WordHelpers.SimplePara("") }),
            WordHelpers.Cell(signatureWidths[1],
                new[] { WordHelpers.SimplePara("(подпись)", 8, false, JustificationValues.Center) }),
            WordHelpers.Cell(signatureWidths[2], new[] { WordHelpers.SimplePara("") }),
            WordHelpers.Cell(signatureWidths[3],
                new[] { WordHelpers.SimplePara("(расшифровка подписи)", 8, false, JustificationValues.Center) })
        });

        body.Append(WordHelpers.MakeTable(signatureWidths, false, new[] { lineRow, labelRow }));
    }
}