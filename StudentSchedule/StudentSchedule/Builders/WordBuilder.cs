using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace StudentSchedule.Builders;

internal class WordBuilder
{
    private readonly string _filePath;
    private readonly Document _document;
    private readonly Body _body;

    public WordBuilder(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentNullException(nameof(filePath));
        }

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        _filePath = filePath;
        _document = new Document();
        _body = _document.AppendChild(new Body());
    }

    public WordBuilder AddHeader(string header)
    {
        if (string.IsNullOrWhiteSpace(header))
        {
            throw new ArgumentNullException(nameof(header));
        }

        var run = new Run(
            new RunProperties(new Bold(), new FontSize { Val = "32" }),
            new Text(header) { Space = SpaceProcessingModeValues.Preserve });
        _body.AppendChild(new Paragraph(run));
        return this;
    }

    public WordBuilder AddParagraph(string text)
    {
        var run = new Run(new Text(text ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve });
        _body.AppendChild(new Paragraph(run));
        return this;
    }

    public WordBuilder AddTable(int[] widths, List<string[]> data)
    {
        if (widths is null || widths.Length == 0)
        {
            throw new ArgumentNullException(nameof(widths));
        }

        if (data is null || data.Count == 0)
        {
            throw new ArgumentNullException(nameof(data));
        }

        if (data.Any(x => x.Length != widths.Length))
        {
            throw new InvalidOperationException("Количество колонок в данных не совпадает с количеством заданных ширин.");
        }

        var table = new Table();
        table.AppendChild(new TableProperties(
            new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 12 },
                new BottomBorder { Val = BorderValues.Single, Size = 12 },
                new LeftBorder { Val = BorderValues.Single, Size = 12 },
                new RightBorder { Val = BorderValues.Single, Size = 12 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 12 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 12 })));

        var headerRow = new TableRow(
            data.First().Select((text, j) => CreateCell(widths[j], text, true)));
        table.AppendChild(headerRow);

        table.Append(data.Skip(1).Select(row =>
            new TableRow(row.Select((text, j) => CreateCell(widths[j], text, false)))));

        _body.AppendChild(table);
        _body.AppendChild(new Paragraph());
        return this;
    }

    public void Build()
    {
        using var wordDocument = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
        var mainPart = wordDocument.AddMainDocumentPart();
        mainPart.Document = _document;
        mainPart.Document.Save();
    }

    private static TableCell CreateCell(int width, string text, bool bold)
    {
        var runProperties = new RunProperties();
        if (bold)
        {
            runProperties.Append(new Bold());
        }

        return new TableCell(
            new TableCellProperties(new TableCellWidth { Width = width.ToString(), Type = TableWidthUnitValues.Dxa }),
            new Paragraph(new Run(
                runProperties,
                new Text(text ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve })));
    }
}