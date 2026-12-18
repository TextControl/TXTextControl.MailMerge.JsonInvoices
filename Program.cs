using System.Globalization;
using System.Text.Json;
using TXTextControl.MailMerge.JsonInvoices;
using TXTextControl.MailMerge.JsonInvoices.Models;

try
{
    string dataPath = args.Length > 0 ? Path.GetFullPath(args[0]) : Path.Combine(AppContext.BaseDirectory, "Data", "invoices.json");
    string outputDirectory = Path.GetFullPath(args.Length > 1 ? args[1] : "Output");
    string templatePath = args.Length > 2 ? Path.GetFullPath(args[2]) : Path.Combine(AppContext.BaseDirectory, "Templates", "invoice-template.docx");

    var invoices = JsonSerializer.Deserialize<List<Invoice>>(File.ReadAllText(dataPath))
        ?? throw new InvalidDataException("The JSON must contain an invoice array.");
    InvoiceValidator.Validate(invoices);

    Directory.CreateDirectory(outputDirectory);
    foreach (var invoice in invoices)
    {
        // Each call reloads the untouched template into its own control.
        InvoiceGenerator.Generate(invoice, templatePath, outputDirectory);
        Console.WriteLine($"{invoice.InvoiceNumber}: {invoice.Items.Count} items; USD {invoice.GrandTotal.ToString("N2", CultureInfo.GetCultureInfo("en-US"))}; DOCX + PDF");
    }
    Console.WriteLine("Output: " + outputDirectory);
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine("Invoice generation failed: " + exception.Message);
    return 1;
}
