using System.Globalization;
using System.Text.Json;
using TXTextControl;
using TXTextControl.DocumentServer;
using TXTextControl.DocumentServer.Fields;
using TXTextControl.MailMerge.JsonInvoices.Models;

namespace TXTextControl.MailMerge.JsonInvoices;

public static class InvoiceGenerator
{
    public static void Generate(Invoice invoice, string templatePath, string outputDirectory)
    {
        using var tx = new ServerTextControl();
        tx.Create();
        tx.Load(templatePath, StreamType.WordprocessingML, new LoadSettings
        {
            ApplicationFieldFormat = ApplicationFieldFormat.MSWord,
            LoadSubTextParts = true
        });

        ApplyFieldFormats(tx);

        using var mailMerge = new TXTextControl.DocumentServer.MailMerge
        {
            TextComponent = tx,
            DataSourceCulture = CultureInfo.InvariantCulture,
            MergeCulture = CultureInfo.GetCultureInfo("en-US"),
            RemoveEmptyBlocks = true
        };

        if (!mailMerge.GetBlockNames().Contains("Items", StringComparer.Ordinal))
            throw new InvalidDataException("The template needs an Items merge block.");

        // A single JSON object per merge creates one invoice. It still contains
        // the nested Customer object and the complete Items array.
        string mergeJson = JsonSerializer.Serialize(invoice);
        mailMerge.MergeJsonData(mergeJson);

        tx.Save(Path.Combine(outputDirectory, invoice.InvoiceNumber + ".docx"), StreamType.WordprocessingML);
        tx.Save(Path.Combine(outputDirectory, invoice.InvoiceNumber + ".pdf"), StreamType.AdobePDF);
    }

    public static void ApplyFieldFormats(ServerTextControl tx)
    {
        foreach (IFormattedText textPart in tx.TextParts)
        {
            foreach (ApplicationField applicationField in textPart.ApplicationFields)
            {
                if (applicationField.TypeName != "MERGEFIELD") continue;
                var field = new MergeField(applicationField);
                switch (field.Name)
                {
                    case "InvoiceDate":
                    case "DueDate":
                        field.DateTimeFormat = "MMMM d, yyyy";
                        break;
                    case "UnitPrice":
                    case "LineTotal":
                    case "Subtotal":
                    case "TaxAmount":
                    case "GrandTotal":
                        field.NumericFormat = "$#,##0.00";
                        break;
                    case "Quantity":
                        field.NumericFormat = "0.##";
                        break;
                    case "TaxRate":
                        field.NumericFormat = "0%";
                        break;
                }
            }
        }
    }
}
