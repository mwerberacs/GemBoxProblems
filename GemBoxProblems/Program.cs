using GemBox.Document;
using GemBox.Document.Drawing;
using GemBox.Document.Tables;
using GemBox.Pdf;
using SaveOptions = GemBox.Document.SaveOptions;

namespace GemBoxProblems;

public static class Program
{
    private static readonly string RunId = DateTime.Now.ToFileTimeUtc().ToString();
    private static readonly string OutputDirectory = $"{Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
    )}\\Output";

    public static void Main(string[] _)
    {
        GemBox.Document.ComponentInfo.SetLicense("FREE-LIMITED-KEY");
        GemBox.Pdf.ComponentInfo.SetLicense("FREE-LIMITED-KEY");
        Directory.CreateDirectory(OutputDirectory);
        Console.WriteLine($"Run ID: {RunId}");
        Console.WriteLine($"Output directory: {OutputDirectory}");
        UnevenLine();
        InconsistentBorderWidth();
    }

    public static void InconsistentBorderWidth()
    {
        DocumentModel doc = new();
        Section section = new(doc);
        doc.Sections.Add(section);

        TableCell cell = new(doc, "Hello World!");
        TableRow row = new(doc, cell);
        Table table = new(doc, row)
        {
            TableFormat =
            {
                PreferredWidth = new(100, TableWidthUnit.Percentage)
            }
        };

        table.TableFormat.Borders.SetBorders(MultipleBorderTypes.All, BorderStyle.None, Color.Empty, 0);
        table.TableFormat.Borders.Add(MultipleBorderTypes.Bottom, BorderStyle.ThickThinSmallGap, Color.Red, 2);
        section.Blocks.Add(table);

        var docxPath = GetPath("InconsistentBorderWidth", "docx");
        doc.Save(docxPath);
        Console.WriteLine($"Saved to {docxPath}");

        using MemoryStream ms = new();
        doc.Save(ms, SaveOptions.PdfDefault);
        var pdf = PdfDocument.Load(ms);
        var pdfPath = GetPath("InconsistentBorderWidth", "pdf");
        pdf.Save(pdfPath);
        Console.WriteLine($"Saved to {pdfPath}");

    }
    public static void UnevenLine()
    {
        DocumentModel doc = new();
        Section section = new(doc);
        doc.Sections.Add(section);

        PageSetup ps = section.PageSetup;
        double width = ps.PageWidth - ps.PageMargins.Left - ps.PageMargins.Right;

        HorizontalPosition hPos = new(HorizontalPositionType.Center,
            HorizontalPositionAnchor.Page);

        VerticalPosition vPos = new(-0.05, LengthUnit.Inch, VerticalPositionAnchor.Margin);

        Size size = new(width, 2);

        FloatingLayout layout = new(hPos, vPos, size)
        {
            WrappingStyle = TextWrappingStyle.Tight
        };

        Shape line = new(doc, ShapeType.Line, layout)
        {
            Outline =
            {
                Width = 2,
                CompoundType = PenCompoundType.ThinThick,
            },
        };

        line.Outline.Fill.SetSolid(Color.Red);
        line.Fill.SetSolid(Color.Red);

        section.Blocks.Add(new Paragraph(doc, line));

        var path = GetPath("UnevenLine", "docx");
        doc.Save(path);
        Console.WriteLine($"Saved to {path}");
    }

    private static string GetPath(string fileNameBase, string extension)
    {
        var path = FormatPath(fileNameBase);
        var i = 0;
        while (File.Exists(path))
        {
            path = FormatPath($"{fileNameBase}_({++i})");
        }

        return path;

        string FormatPath(string fileName)
        {
            return $"{OutputDirectory}\\{RunId}_{fileName}.{extension}";
        }
    }
}