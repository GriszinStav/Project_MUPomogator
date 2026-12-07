using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using MUP_helper.Models;

namespace MUP_helper.Services.Export;

public static class StatementWordExporter
{
    public static byte[] Create(ExamStatement statement)
    {
        using var stream = new MemoryStream();

        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            var mainPart = document.AddMainDocumentPart();
            var body = new Body();

            AppendHeader(body, statement);
            AppendStudentsTable(body, statement);
            AppendCriteriaTable(body, statement);
            AppendSignature(body, statement);

            body.Append(WordHelpers.Section());

            mainPart.Document = new Document(body);
            mainPart.Document.Save();
        }

        return stream.ToArray();
    }

    private static void AppendHeader(Body body, ExamStatement statement)
    {
        body.Append(WordHelpers.SimplePara(
            statement.OrganizationName, 12, false, JustificationValues.Center, 0, 8));

        body.Append(WordHelpers.Para(new[]
        {
            WordHelpers.MakeRun("Очная", 12, true, false, true),
            WordHelpers.MakeRun(" (заочная) форма обучения")
        }, JustificationValues.Center, 0, 8));

        body.Append(WordHelpers.SimplePara(
            "ЗАЧЕТНО-ЭКЗАМЕНАЦИОННАЯ ВЕДОМОСТЬ", 14, true, JustificationValues.Center, 6, 10));

        body.Append(InfoLine("Учебный год: ", statement.AcademicYear, true,
            " / семестр: ", statement.Semester));
        body.Append(InfoLine("Форма промежуточной аттестации: ", statement.AttestationForm, false));
        body.Append(InfoLine("Группа: ", statement.GroupName, true));
        body.Append(InfoLine("Профессия/специальность: ", statement.Specialty, false));
        body.Append(InfoLine("Учебный предмет, курс, дисциплина образовательной программы: ",
            statement.Discipline, false));
        body.Append(InfoLine("Общая трудоемкость по учебному плану (час): ", statement.TotalHours, true));
        body.Append(InfoLine("Фамилия, Имя, Отчество преподавателя: ", statement.TeacherName, false));

        var last = InfoLine("Дата проведения: ", statement.DateText, true);
        body.Append(last);
        body.Append(WordHelpers.SimplePara("", 6));
    }

    private static Paragraph InfoLine(
        string label,
        string value,
        bool underline,
        string? secondLabel = null,
        string? secondValue = null)
    {
        var runs = new List<Run>
        {
            WordHelpers.MakeRun(label),
            WordHelpers.MakeRun(value, 12, true, false, underline)
        };

        if (secondLabel is not null && secondValue is not null)
        {
            runs.Add(WordHelpers.MakeRun(secondLabel));
            runs.Add(WordHelpers.MakeRun(secondValue, 12, true, false, underline));
        }

        return WordHelpers.Para(runs, after: 2);
    }

    private static void AppendStudentsTable(Body body, ExamStatement statement)
    {
        var widths = new[] { 560, 3300, 1500, 800, 1100, 2378 };

        TableCell Head(int index, string text, int span = 1, MergedCellValues? merge = null) =>
            WordHelpers.Cell(
                span == 2 ? widths[index] + widths[index + 1] : widths[index],
                new[] { WordHelpers.SimplePara(text, 10, true, JustificationValues.Center) },
                span,
                merge);

        TableCell Continue(int index) =>
            WordHelpers.Cell(widths[index], Array.Empty<Paragraph>(), 1, MergedCellValues.Continue);

        var rows = new List<TableRow>
        {
            WordHelpers.Row(new[]
            {
                Head(0, "№ п/п", 1, MergedCellValues.Restart),
                Head(1, "Фамилия, имя, отчество обучающегося", 1, MergedCellValues.Restart),
                Head(2, "Номер зачетной книжки", 1, MergedCellValues.Restart),
                Head(3, "Оценка", 2),
                Head(5, "Подпись преподавателя", 1, MergedCellValues.Restart)
            }, 0, true),
            WordHelpers.Row(new[]
            {
                Continue(0),
                Continue(1),
                Continue(2),
                Head(3, "цифрой"),
                Head(4, "прописью"),
                Continue(5)
            }, 0, true)
        };

        foreach (var row in statement.PrintRows)
        {
            rows.Add(WordHelpers.Row(new[]
            {
                WordHelpers.Cell(widths[0], new[]
                    { WordHelpers.SimplePara($"{row.Number}.", 10, true, JustificationValues.Center) }),
                WordHelpers.Cell(widths[1], new[]
                    { WordHelpers.SimplePara(row.FullName, 10) }),
                WordHelpers.Cell(widths[2], new[]
                    { WordHelpers.SimplePara(row.RecordBookNumber, 10, false, JustificationValues.Center) }),
                WordHelpers.Cell(widths[3], new[]
                    { WordHelpers.SimplePara(row.GradeDigit, 10, true, JustificationValues.Center) }),
                WordHelpers.Cell(widths[4], new[]
                    { WordHelpers.SimplePara(row.GradeWord, 10, true, JustificationValues.Center) }),
                WordHelpers.Cell(widths[5], new[] { WordHelpers.SimplePara("", 10) })
            }, 340));
        }

        body.Append(WordHelpers.MakeTable(widths, true, rows));
        body.Append(WordHelpers.SimplePara("", 6));
    }

    private static void AppendCriteriaTable(Body body, ExamStatement statement)
    {
        var widths = new[] { 5800, 3838 };

        var rows = new List<TableRow>
        {
            WordHelpers.Row(new[]
            {
                WordHelpers.Cell(widths[0], new[]
                    { WordHelpers.SimplePara("Критерий", 10, true, JustificationValues.Center) }),
                WordHelpers.Cell(widths[1], new[]
                    { WordHelpers.SimplePara("Показатели", 10, true, JustificationValues.Center) })
            })
        };

        foreach (var criterion in statement.CriteriaRows)
        {
            rows.Add(WordHelpers.Row(new[]
            {
                WordHelpers.Cell(widths[0], new[]
                {
                    WordHelpers.SimplePara(criterion.Label, 10, false,
                        criterion.IsSubItem ? JustificationValues.Right : JustificationValues.Left)
                }),
                WordHelpers.Cell(widths[1], new[]
                    { WordHelpers.SimplePara(criterion.Value, 10, false, JustificationValues.Center) })
            }, 300));
        }

        body.Append(WordHelpers.MakeTable(widths, true, rows));
    }

    private static void AppendSignature(Body body, ExamStatement statement)
    {
        body.Append(WordHelpers.SimplePara("", 12, before: 24));

        var widths = new[] { 1900, 2000, 300, 2600 };

        var lineRow = WordHelpers.Row(new[]
        {
            WordHelpers.Cell(widths[0],
                new[] { WordHelpers.SimplePara("Преподаватель", 12, true) },
                vAlign: TableVerticalAlignmentValues.Bottom),
            WordHelpers.Cell(widths[1], new[] { WordHelpers.SimplePara("") }, bottomBorder: true),
            WordHelpers.Cell(widths[2],
                new[] { WordHelpers.SimplePara("/", 12, false, JustificationValues.Center) },
                vAlign: TableVerticalAlignmentValues.Bottom),
            WordHelpers.Cell(widths[3],
                new[] { WordHelpers.SimplePara(statement.TeacherShortName, 11, false, JustificationValues.Center) },
                bottomBorder: true,
                vAlign: TableVerticalAlignmentValues.Bottom)
        }, 400);

        var labelRow = WordHelpers.Row(new[]
        {
            WordHelpers.Cell(widths[0], new[] { WordHelpers.SimplePara("") }),
            WordHelpers.Cell(widths[1],
                new[] { WordHelpers.SimplePara("(Подпись)", 8, false, JustificationValues.Center) }),
            WordHelpers.Cell(widths[2], new[] { WordHelpers.SimplePara("") }),
            WordHelpers.Cell(widths[3],
                new[] { WordHelpers.SimplePara("(Расшифровка подписи)", 8, false, JustificationValues.Center) })
        });

        body.Append(WordHelpers.MakeTable(widths, false, new[] { lineRow, labelRow }));

        body.Append(WordHelpers.Para(new[]
        {
            WordHelpers.MakeRun("Дата " + statement.DateText, 12, true)
        }, JustificationValues.Right, 12, 0));
    }
}