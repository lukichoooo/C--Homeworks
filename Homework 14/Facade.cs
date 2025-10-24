
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
internal interface IReportGenerator
{
    void GenerateReport();
}
internal class HtmlReportGenerator : IReportGenerator
{
    public void GenerateReport()
    {
        Console.WriteLine("Generating HTML report");
        File.WriteAllText("htmlReport.html",
        @"<header>My Header</header>
<body>
Video provides a powerful way to help you prove your point. When you click
Online Video, you can paste in the embed code for the video you want to add.
</body>
<footer>My Footer</footer>");
    }
}
internal class PdfReportGenerator : IReportGenerator
{
    public void GenerateReport()
    {
        Console.WriteLine("Generating PDF report");

        using var writer = new PdfWriter("pdfReport.pdf");
        using var pdf = new PdfDocument(writer);
        var doc = new Document(pdf);

        doc.Add(new Paragraph("Header: I’m using Facade Pattern"));
        doc.Add(new Paragraph("Body: Video provides a powerful way to help you prove your point..."));
        doc.Add(new Paragraph("Footer: Page 1"));

        doc.Close();
    }
}

public interface IReportGeneratorFacade
{
    void GenerateReports();
    void GenerateHtmlReport();
    void GeneratePdfReport();
}

public class ReportGeneratorFacade : IReportGeneratorFacade
{
    private readonly IReportGenerator _htmlReportGenerator = new HtmlReportGenerator();
    private readonly IReportGenerator _pdfReportGenerator = new PdfReportGenerator();

    public void GenerateReports()
    {
        _htmlReportGenerator.GenerateReport();
        _pdfReportGenerator.GenerateReport();
    }

    public void GenerateHtmlReport()
    {
        _htmlReportGenerator.GenerateReport();
    }

    public void GeneratePdfReport()
    {
        _pdfReportGenerator.GenerateReport();
    }
}
