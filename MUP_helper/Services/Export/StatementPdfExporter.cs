using MUP_helper.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MUP_helper.Services.Export;

public static class StatementPdfExporter
{
    // Запасные шрифты нужны для Linux/macOS, где Times New Roman может отсутствовать
    private static readonly string[] FontNames = { "Times New Roman", "Liberation Serif", "Tinos", "DejaVu Serif" };

    private enum Align
    {
        Left,
        Center,
        Right
    }

    public static byte[] Create(ExamStatement statement)
    {
        PdfSettings.Apply();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginVertical(1.5f, Unit.Centimetre);
                page.MarginHorizontal(1.8f, Unit.Centimetre);
                page.DefaultTextStyle(style => style.FontFamily(FontNames).FontSize(12));

                page.Content().Column(column =>
                {
                    column.Spacing(5);

                    column.Item().Element(item => Centered(item, statement.OrganizationName, 12, false));

                    column.Item().Text(t =>
                    {
                        t.AlignCenter();
                        t.Span("Очная").Bold().Underline();
                        t.Span(" (заочная) форма обучения");
                    });

                    column.Item().PaddingVertical(6)
                        .Element(item => Centered(item, "ЗАЧЕТНО-ЭКЗАМЕНАЦИОННАЯ ВЕДОМОСТЬ", 14, true));

                    column.Item().Text(t =>
                    {
                        t.Span("Учебный год: ");
                        t.Span(statement.AcademicYear).Bold().Underline();
                        t.Span(" / семестр: ");
                        t.Span(statement.Semester).Bold().Underline();
                    });

                    column.Item().Element(item => InfoLine(item, "Форма промежуточной аттестации: ",
                        statement.AttestationForm, false));
                    column.Item().Element(item => InfoLine(item, "Группа: ", statement.GroupName, true));
                    column.Item().Element(item => InfoLine(item, "Профессия/специальность: ",
                        statement.Specialty, false));
                    column.Item().Element(item => InfoLine(item,
                        "Учебный предмет, курс, дисциплина образовательной программы: ",
                        statement.Discipline, false));
                    column.Item().Element(item => InfoLine(item,
                        "Общая трудоемкость по учебному плану (час): ", statement.TotalHours, true));
                    column.Item().Element(item => InfoLine(item,
                        "Фамилия, Имя, Отчество преподавателя: ", statement.TeacherName, false));
                    column.Item().Element(item => InfoLine(item, "Дата проведения: ",
                        statement.DateText, true));

                    column.Item().PaddingTop(8).Table(table => ComposeStudents(table, statement));

                    column.Item().PaddingTop(12).ShowEntire().Table(table => ComposeCriteria(table, statement));

                    column.Item().PaddingTop(28).ShowEntire().Column(sign => ComposeSignature(sign, statement));
                });
            });
        }).GeneratePdf();
    }

    private static void ComposeStudents(TableDescriptor table, ExamStatement statement)
    {
        table.ColumnsDefinition(columns =>
        {
            columns.ConstantColumn(28);
            columns.RelativeColumn();
            columns.ConstantColumn(75);
            columns.ConstantColumn(40);
            columns.ConstantColumn(55);
            columns.ConstantColumn(119);
        });

        table.Header(header =>
        {
            header.Cell().Row(1).Column(1).RowSpan(2).Element(c => HeaderCell(c, "№ п/п"));
            header.Cell().Row(1).Column(2).RowSpan(2)
                .Element(c => HeaderCell(c, "Фамилия, имя, отчество обучающегося"));
            header.Cell().Row(1).Column(3).RowSpan(2).Element(c => HeaderCell(c, "Номер зачетной книжки"));
            header.Cell().Row(1).Column(4).ColumnSpan(2).Element(c => HeaderCell(c, "Оценка"));
            header.Cell().Row(2).Column(4).Element(c => HeaderCell(c, "цифрой"));
            header.Cell().Row(2).Column(5).Element(c => HeaderCell(c, "прописью"));
            header.Cell().Row(1).Column(6).RowSpan(2).Element(c => HeaderCell(c, "Подпись преподавателя"));
        });

        foreach (var row in statement.PrintRows)
        {
            table.Cell().Element(c => BodyCell(c, $"{row.Number}.", Align.Center, true));
            table.Cell().Element(c => BodyCell(c, row.FullName, Align.Left));
            table.Cell().Element(c => BodyCell(c, row.RecordBookNumber, Align.Center));
            table.Cell().Element(c => BodyCell(c, row.GradeDigit, Align.Center, true));
            table.Cell().Element(c => BodyCell(c, row.GradeWord, Align.Center, true));
            table.Cell().Element(c => BodyCell(c, "", Align.Center));
        }
    }

    private static void ComposeCriteria(TableDescriptor table, ExamStatement statement)
    {
        table.ColumnsDefinition(columns =>
        {
            columns.RelativeColumn(3);
            columns.RelativeColumn(2);
        });

        table.Cell().Element(c => BodyCell(c, "Критерий", Align.Center, true));
        table.Cell().Element(c => BodyCell(c, "Показатели", Align.Center, true));

        foreach (var criterion in statement.CriteriaRows)
        {
            table.Cell().Element(c => BodyCell(c, criterion.Label,
                criterion.IsSubItem ? Align.Right : Align.Left));
            table.Cell().Element(c => BodyCell(c, criterion.Value, Align.Center));
        }
    }

    private static void ComposeSignature(ColumnDescriptor column, ExamStatement statement)
    {
        column.Item().Row(row =>
        {
            row.AutoItem().AlignBottom().Text("Преподаватель").Bold();

            row.ConstantItem(12);

            row.ConstantItem(120).Column(c =>
            {
                c.Item().Height(20).BorderBottom(0.75f);
                c.Item().Element(item => Centered(item, "(Подпись)", 8, false));
            });

            row.ConstantItem(10).AlignBottom().AlignCenter().Text("/");

            row.ConstantItem(170).Column(c =>
            {
                c.Item().Height(20).BorderBottom(0.75f)
                    .AlignBottom().Element(item => Centered(item, statement.TeacherShortName, 11, false));
                c.Item().Element(item => Centered(item, "(Расшифровка подписи)", 8, false));
            });
        });

        column.Item().PaddingTop(10).Text(t =>
        {
            t.AlignRight();
            t.Span("Дата " + statement.DateText).Bold();
        });
    }

    private static void InfoLine(IContainer container, string label, string value, bool underline)
    {
        container.Text(t =>
        {
            t.Span(label);
            var span = t.Span(value).Bold();
            if (underline)
                span.Underline();
        });
    }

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

    private static void HeaderCell(IContainer container, string text)
    {
        container
            .Border(0.75f).BorderColor(Colors.Black)
            .Padding(2)
            .AlignMiddle()
            .Text(t =>
            {
                t.AlignCenter();
                t.Span(text).FontSize(9).Bold();
            });
    }

    private static void BodyCell(IContainer container, string text, Align align, bool bold = false)
    {
        container
            .Border(0.75f).BorderColor(Colors.Black)
            .MinHeight(20)
            .PaddingHorizontal(3).PaddingVertical(2)
            .AlignMiddle()
            .Text(t =>
            {
                switch (align)
                {
                    case Align.Left:
                        t.AlignLeft();
                        break;
                    case Align.Right:
                        t.AlignRight();
                        break;
                    default:
                        t.AlignCenter();
                        break;
                }

                var span = t.Span(text).FontSize(10);
                if (bold)
                    span.Bold();
            });
    }
}