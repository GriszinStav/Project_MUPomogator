using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace MUP_helper.Services.Export;

internal static class WordHelpers
{
    public const string FontName = "Times New Roman";

    public static Run MakeRun(
        string text,
        double size = 12,
        bool bold = false,
        bool italic = false,
        bool underline = false)
    {
        var properties = new RunProperties();
        properties.Append(new RunFonts
        {
            Ascii = FontName,
            HighAnsi = FontName,
            EastAsia = FontName,
            ComplexScript = FontName
        });

        if (bold)
            properties.Append(new Bold());

        if (italic)
            properties.Append(new Italic());

        properties.Append(new FontSize { Val = HalfPoints(size) });
        properties.Append(new FontSizeComplexScript { Val = HalfPoints(size) });

        if (underline)
            properties.Append(new Underline { Val = UnderlineValues.Single });

        return new Run(properties, new Text(text) { Space = SpaceProcessingModeValues.Preserve });
    }

    public static Paragraph Para(
        IEnumerable<OpenXmlElement> content,
        JustificationValues? align = null,
        double before = 0,
        double after = 0,
        Indentation? indent = null,
        bool pageBreakBefore = false)
    {
        var properties = new ParagraphProperties();

        if (pageBreakBefore)
            properties.Append(new PageBreakBefore());

        properties.Append(new SpacingBetweenLines { Before = Twips(before), After = Twips(after) });

        if (indent is not null)
            properties.Append(indent);

        if (align is not null)
            properties.Append(new Justification { Val = align.Value });

        var paragraph = new Paragraph(properties);

        foreach (var item in content)
            paragraph.Append(item);

        return paragraph;
    }

    public static Paragraph SimplePara(
        string text,
        double size = 12,
        bool bold = false,
        JustificationValues? align = null,
        double before = 0,
        double after = 0,
        bool pageBreakBefore = false)
    {
        return Para(new[] { MakeRun(text, size, bold) }, align, before, after, null, pageBreakBefore);
    }

    public static TableCell Cell(
        int width,
        IEnumerable<Paragraph> paragraphs,
        int gridSpan = 1,
        MergedCellValues? merge = null,
        bool bottomBorder = false,
        TableVerticalAlignmentValues? vAlign = null)
    {
        var properties = new TableCellProperties(
            new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = width.ToString() });

        if (gridSpan > 1)
            properties.Append(new GridSpan { Val = gridSpan });

        if (merge is not null)
            properties.Append(new VerticalMerge { Val = merge.Value });

        if (bottomBorder)
            properties.Append(new TableCellBorders(
                new BottomBorder { Val = BorderValues.Single, Size = 4, Space = 0 }));

        properties.Append(new TableCellVerticalAlignment
        {
            Val = vAlign ?? TableVerticalAlignmentValues.Center
        });

        var cell = new TableCell(properties);
        var hasContent = false;

        foreach (var paragraph in paragraphs)
        {
            cell.Append(paragraph);
            hasContent = true;
        }

        if (!hasContent)
            cell.Append(new Paragraph());

        return cell;
    }

    public static TableRow Row(IEnumerable<TableCell> cells, int minHeight = 0, bool header = false)
    {
        var properties = new TableRowProperties(new CantSplit());

        if (minHeight > 0)
            properties.Append(new TableRowHeight { Val = (uint)minHeight, HeightType = HeightRuleValues.AtLeast });

        if (header)
            properties.Append(new TableHeader());

        var row = new TableRow(properties);

        foreach (var cell in cells)
            row.Append(cell);

        return row;
    }

    public static Table MakeTable(int[] widths, bool borders, IEnumerable<TableRow> rows)
    {
        var properties = new TableProperties(
            new TableWidth { Width = widths.Sum().ToString(), Type = TableWidthUnitValues.Dxa });

        if (borders)
        {
            properties.Append(new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4, Space = 0 },
                new LeftBorder { Val = BorderValues.Single, Size = 4, Space = 0 },
                new BottomBorder { Val = BorderValues.Single, Size = 4, Space = 0 },
                new RightBorder { Val = BorderValues.Single, Size = 4, Space = 0 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Space = 0 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4, Space = 0 }));
        }

        properties.Append(new TableLayout { Type = TableLayoutValues.Fixed });

        var grid = new TableGrid();

        foreach (var width in widths)
            grid.Append(new GridColumn { Width = width.ToString() });

        var table = new Table(properties, grid);

        foreach (var row in rows)
            table.Append(row);

        return table;
    }

    public static SectionProperties Section()
    {
        return new SectionProperties(
            new PageSize { Width = 11906U, Height = 16838U },
            new PageMargin
            {
                Top = 1134,
                Right = 1134U,
                Bottom = 1134,
                Left = 1134U,
                Header = 708U,
                Footer = 708U,
                Gutter = 0U
            });
    }

    private static string HalfPoints(double size) => ((int)Math.Round(size * 2)).ToString();

    private static string Twips(double points) => ((int)Math.Round(points * 20)).ToString();
}