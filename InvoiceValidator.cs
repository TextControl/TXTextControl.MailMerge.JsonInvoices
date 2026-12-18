using System.Text.RegularExpressions;
using TXTextControl.MailMerge.JsonInvoices.Models;

namespace TXTextControl.MailMerge.JsonInvoices;

public static class InvoiceValidator
{
    public static void Validate(IReadOnlyList<Invoice> invoices)
    {
        if (invoices.Count == 0) throw new InvalidDataException("The invoice array is empty.");
        var numbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var invoice in invoices)
        {
            if (invoice is null || string.IsNullOrWhiteSpace(invoice.InvoiceNumber) ||
                !Regex.IsMatch(invoice.InvoiceNumber, @"\AINV-[0-9]{4}-[0-9]{4}\z") || !numbers.Add(invoice.InvoiceNumber))
                throw new InvalidDataException("Use unique invoice numbers in the form INV-2026-1201.");
            if (invoice.Customer?.Contact is null || invoice.Customer.Address is null ||
                string.IsNullOrWhiteSpace(invoice.Customer.Name) || string.IsNullOrWhiteSpace(invoice.Customer.Contact.Name) ||
                string.IsNullOrWhiteSpace(invoice.Customer.Address.Street) || string.IsNullOrWhiteSpace(invoice.Customer.Address.City) ||
                string.IsNullOrWhiteSpace(invoice.Customer.Address.PostalCode) || string.IsNullOrWhiteSpace(invoice.Customer.Address.Country))
                throw new InvalidDataException($"{invoice.InvoiceNumber}: supply the customer, contact and postal address.");
            if (invoice.InvoiceDate == default || invoice.DueDate < invoice.InvoiceDate || invoice.TaxRate is < 0 or > 1)
                throw new InvalidDataException($"{invoice.InvoiceNumber}: check the dates and fractional tax rate.");
            if (invoice.Items is null || invoice.Items.Count == 0 || invoice.Items.Any(item => item is null ||
                string.IsNullOrWhiteSpace(item.Description) || item.Quantity <= 0 || item.UnitPrice < 0))
                throw new InvalidDataException($"{invoice.InvoiceNumber}: supply at least one valid invoice item.");
        }
    }
}
