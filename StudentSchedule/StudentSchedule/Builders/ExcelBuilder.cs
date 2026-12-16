using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace StudentSchedule.Builders;

internal class ExcelBuilder
{
    private enum CellStyle
    {
        Text = 0,
        Header = 1,
        TableHeader = 2,
        TableCell = 3,
        TableTotal = 4
    }

    private readonly string _filePath;
    private readonly SheetData _sheetData = new();
    private readonly MergeCells _mergeCells = new();
    private readonly Columns _columns = new();
    private uint _rowIndex = 1;

    public ExcelBuilder(string filePath)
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
    }

    public ExcelBuilder AddHeader(string header, int startIndex, int count)
    {
        if (string.IsNullOrWhiteSpace(header))
        {
            throw new ArgumentNullException(nameof(header));
        }

        if (startIndex < 0 || count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        var cells = Enumerable.Range(startIndex, count)
            .Select(i => CreateCell(i, i == startIndex ? header : string.Empty, CellStyle.Header))
            .ToList();
        _sheetData.Append(new Row(cells) { RowIndex = _rowIndex });

        if (count > 1)
        {
            _mergeCells.Append(new MergeCell
            {
                Reference = $"{GetColumnName(startIndex)}{_rowIndex}:{GetColumnName(startIndex + count - 1)}{_rowIndex}"
            });
        }

        _rowIndex++;
        return this;
    }

    public ExcelBuilder AddParagraph(string text, int columnIndex)
    {
        if (columnIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(columnIndex));
        }

        _sheetData.Append(new Row(CreateCell(columnIndex, text, CellStyle.Text)) { RowIndex = _rowIndex });
        _rowIndex += 2;
        return this;
    }

    public ExcelBuilder AddTable(int[] columnsWidths, List<string[]> data, bool hasTotalRow = false)
    {
        if (columnsWidths is null || columnsWidths.Length == 0)
        {
            throw new ArgumentNullException(nameof(columnsWidths));
        }

        if (data is null || data.Count == 0)
        {
            throw new ArgumentNullException(nameof(data));
        }

        if (data.Any(x => x.Length != columnsWidths.Length))
        {
            throw new InvalidOperationException("Количество колонок в данных не совпадает с количеством заданных ширин.");
        }

        if (hasTotalRow && data.Count < 2)
        {
            throw new InvalidOperationException("Для строки «Итого» в таблице должна быть шапка и хотя бы одна строка данных.");
        }

        if (_columns.HasChildren)
        {
            throw new InvalidOperationException("В документ уже добавлена таблица.");
        }

        const int widthCoefficient = 2;
        _columns.Append(columnsWidths.Select((width, i) => new Column
        {
            Min = (uint)(i + 1),
            Max = (uint)(i + 1),
            Width = width * widthCoefficient,
            CustomWidth = true
        }));

        for (var i = 0; i < data.Count; i++)
        {
            var style = i == 0
                ? CellStyle.TableHeader
                : hasTotalRow && i == data.Count - 1 ? CellStyle.TableTotal : CellStyle.TableCell;

            var cells = data[i].Select((text, j) => CreateCell(j, text, style)).ToList();
            _sheetData.Append(new Row(cells) { RowIndex = _rowIndex });
            _rowIndex++;
        }

        return this;
    }

    public void Build()
    {
        using var spreadsheetDocument = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
        var workbookPart = spreadsheetDocument.AddWorkbookPart();
        GenerateStyles(workbookPart);
        workbookPart.Workbook = new Workbook();

        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        var worksheet = new Worksheet();
        if (_columns.HasChildren)
        {
            worksheet.Append(_columns);
        }

        worksheet.Append(_sheetData);
        if (_mergeCells.HasChildren)
        {
            worksheet.Append(_mergeCells);
        }

        worksheetPart.Worksheet = worksheet;

        var sheets = workbookPart.Workbook.AppendChild(new Sheets());
        sheets.Append(new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = "Отчёт"
        });

        workbookPart.Workbook.Save();
    }

    private Cell CreateCell(int columnIndex, string text, CellStyle style)
    {
        return new Cell
        {
            CellReference = $"{GetColumnName(columnIndex)}{_rowIndex}",
            DataType = CellValues.InlineString,
            StyleIndex = (uint)style,
            InlineString = new InlineString(new Text(text ?? string.Empty))
        };
    }

    private static void GenerateStyles(WorkbookPart workbookPart)
    {
        var fonts = new Fonts(
            new DocumentFormat.OpenXml.Spreadsheet.Font(
                new FontSize { Val = 11 },
                new FontName { Val = "Calibri" }),
            new DocumentFormat.OpenXml.Spreadsheet.Font(
                new Bold(),
                new FontSize { Val = 11 },
                new FontName { Val = "Calibri" }))
        { Count = 2 };

        var fills = new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 }))
        { Count = 2 };

        var borders = new Borders(
            new Border(
                new LeftBorder(),
                new RightBorder(),
                new TopBorder(),
                new BottomBorder(),
                new DiagonalBorder()),
            new Border(
                new LeftBorder { Style = BorderStyleValues.Thin },
                new RightBorder { Style = BorderStyleValues.Thin },
                new TopBorder { Style = BorderStyleValues.Thin },
                new BottomBorder { Style = BorderStyleValues.Thin },
                new DiagonalBorder()))
        { Count = 2 };

        var cellFormats = new CellFormats(
            CreateFormat(fontId: 0, borderId: 0, HorizontalAlignmentValues.Left),
            CreateFormat(fontId: 1, borderId: 0, HorizontalAlignmentValues.Center),
            CreateFormat(fontId: 1, borderId: 1, HorizontalAlignmentValues.Center),
            CreateFormat(fontId: 0, borderId: 1, HorizontalAlignmentValues.Left),
            CreateFormat(fontId: 1, borderId: 1, HorizontalAlignmentValues.Left))
        { Count = 5 };

        var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        stylesPart.Stylesheet = new Stylesheet(fonts, fills, borders, cellFormats);
    }

    private static CellFormat CreateFormat(uint fontId, uint borderId, HorizontalAlignmentValues horizontal)
    {
        return new CellFormat(new Alignment
        {
            Horizontal = horizontal,
            Vertical = VerticalAlignmentValues.Center,
            WrapText = true
        })
        {
            NumberFormatId = 0,
            FormatId = 0,
            FillId = 0,
            FontId = fontId,
            BorderId = borderId,
            ApplyFont = true,
            ApplyBorder = true,
            ApplyAlignment = true
        };
    }

    private static string GetColumnName(int columnIndex)
    {
        var columnName = string.Empty;
        var number = columnIndex + 1;
        while (number > 0)
        {
            var modulo = (number - 1) % 26;
            columnName = (char)('A' + modulo) + columnName;
            number = (number - modulo) / 26;
        }

        return columnName;
    }
}