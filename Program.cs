public abstract class Report
{
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }

    protected Report(string title, string content)
    {
        Title = title;
        Content = content;
        CreatedAt = DateTime.Now;
    }

    // Prototype: метод клонирования
    public abstract Report Clone();

    public override string ToString()
    {
        return $"{GetType().Name} | {Title} | Создан: {CreatedAt}";
    }
}
public class PdfReport : Report
{
    public string PdfVersion { get; set; }

    public PdfReport(string title, string content, string pdfVersion)
        : base(title, content)
    {
        PdfVersion = pdfVersion;
    }

    public override Report Clone()
    {
        // MemberwiseClone() делает поверхностную копию
        return (PdfReport)MemberwiseClone();
    }

    public override string ToString()
    {
        return base.ToString() + $" | PDF версия: {PdfVersion}";
    }
}

public class ExcelReport : Report
{
    public int SheetCount { get; set; }

    public ExcelReport(string title, string content, int sheetCount)
        : base(title, content)
    {
        SheetCount = sheetCount;
    }

    public override Report Clone()
    {
        return (ExcelReport)MemberwiseClone();
    }

    public override string ToString()
    {
        return base.ToString() + $" | Листов: {SheetCount}";
    }
}

public class HtmlReport : Report
{
    public string CssTheme { get; set; }

    public HtmlReport(string title, string content, string cssTheme)
        : base(title, content)
    {
        CssTheme = cssTheme;
    }

    public override Report Clone()
    {
        return (HtmlReport)MemberwiseClone();
    }

    public override string ToString()
    {
        return base.ToString() + $" | Тема CSS: {CssTheme}";
    }
}
// Интерфейс создателя
public interface IReportFactory
{
    Report CreateReport(string title, string content);
}

// Конкретные фабрики
public class PdfReportFactory : IReportFactory
{
    public Report CreateReport(string title, string content)
    {
        return new PdfReport(title, content, "1.7");
    }
}

public class ExcelReportFactory : IReportFactory
{
    public Report CreateReport(string title, string content)
    {
        return new ExcelReport(title, content, 3);
    }
}

public class HtmlReportFactory : IReportFactory
{
    public Report CreateReport(string title, string content)
    {
        return new HtmlReport(title, content, "dark");
    }
}
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Factory Method: создаём отчёты через фабрики
        IReportFactory pdfFactory = new PdfReportFactory();
        IReportFactory excelFactory = new ExcelReportFactory();
        IReportFactory htmlFactory = new HtmlReportFactory();

        Report originalPdf = pdfFactory.CreateReport("Годовой отчёт", "Прибыль выросла на 20%");
        Report originalExcel = excelFactory.CreateReport("Продажи", "Данные по кварталам");
        Report originalHtml = htmlFactory.CreateReport("Документация API", "Swagger-документация");

        Console.WriteLine("=== Оригиналы ===");
        Console.WriteLine(originalPdf);
        Console.WriteLine(originalExcel);
        Console.WriteLine(originalHtml);

        // Prototype: клонирование
        Report clonedPdf = originalPdf.Clone();
        Report clonedExcel = originalExcel.Clone();
        Report clonedHtml = originalHtml.Clone();

        Console.WriteLine("\n=== Клоны ===");
        Console.WriteLine(clonedPdf);
        Console.WriteLine(clonedExcel);
        Console.WriteLine(clonedHtml);

        // Модификация клона не влияет на оригинал
        ((PdfReport)clonedPdf).PdfVersion = "2.0";
        clonedPdf.Title = "Изменённый отчёт";

        Console.WriteLine("\n=== После изменения клона ===");
        Console.WriteLine($"Оригинал PDF: {originalPdf}");
        Console.WriteLine($"Клон PDF: {clonedPdf}");
    }
}

