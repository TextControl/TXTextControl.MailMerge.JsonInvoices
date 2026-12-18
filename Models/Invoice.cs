namespace TXTextControl.MailMerge.JsonInvoices.Models;

public sealed class Invoice
{
    public required string InvoiceNumber { get; init; }
    public required DateOnly InvoiceDate { get; init; }
    public required DateOnly DueDate { get; init; }
    public required Customer Customer { get; init; }
    public required List<InvoiceItem> Items { get; init; }
    public required decimal TaxRate { get; init; }

    // Sample policy: round each line, then tax on the subtotal, away from zero.
    // Use the accounting rules of your application for real invoices.
    public decimal Subtotal => Items.Sum(item => item.LineTotal);
    public decimal TaxAmount => decimal.Round(Subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);
    public decimal GrandTotal => Subtotal + TaxAmount;
}

public sealed class Customer
{
    public required string Name { get; init; }
    public required Contact Contact { get; init; }
    public required Address Address { get; init; }
}

public sealed class Contact
{
    public required string Name { get; init; }
}

public sealed class Address
{
    public required string Street { get; init; }
    public required string City { get; init; }
    public required string PostalCode { get; init; }
    public required string Country { get; init; }
}

public sealed class InvoiceItem
{
    public required string Description { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
    public decimal LineTotal => decimal.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
}
