using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace StudentSchedule.Builders;

internal class PdfBuilder
{
    private const string HeaderStyle = "ReportHeader";

    private readonly string _filePath;
    private readonly Document _document;
    private readonly Section _section;

    public PdfBuilder(string filePath)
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
        DefineStyles();
        _section = _document.AddSection();
    }

    public PdfBuilder AddHeader(string header)
    {
        if (string.IsNullOrWhiteSpace(header))
        {
            throw new ArgumentNullException(nameof(header));
        }

        _section.AddParagraph(header, HeaderStyle);
        return this;
    }

    public PdfBuilder AddParagraph(string text)
    {
        _section.AddParagraph(text ?? string.Empty);
        return this;
    }

    public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
    {
        if (data is null || data.Count == 0)
        {
            throw new ArgumentNullException(nameof(data));
        }

        var chart = new Chart(ChartType.Pie2D);

        var series = chart.SeriesCollection.AddSeries();
        series.Add(data.Select(x => x.Value).ToArray());

        var xSeries = chart.XValues.AddXSeries();
        xSeries.Add(data.Select(x => x.Caption).ToArray());

        chart.DataLabel.Type = DataLabelType.Percent;
        chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
        chart.Width = Unit.FromCentimeter(16);
        chart.Height = Unit.FromCentimeter(12);
        chart.TopArea.AddParagraph(title ?? string.Empty);
        chart.RightArea.AddLegend();

        _section.Add(chart);
        return this;
    }

    public void Build()
    {
        var renderer = new PdfDocumentRenderer { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(_filePath);
    }

    private void DefineStyles()
    {
        var normal = _document.Styles["Normal"]!;
        normal.Font.Name = "Arial";
        normal.Font.Size = 11;

        var header = _document.Styles.AddStyle(HeaderStyle, "Normal");
        header.Font.Bold = true;
        header.Font.Size = 16;
        header.ParagraphFormat.SpaceAfter = Unit.FromCentimeter(0.5);
    }
}