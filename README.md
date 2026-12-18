# C# Word Mail Merge with JSON: Generate Invoices from Nested Data

Generate a separate Word DOCX and PDF invoice for each record in a JSON array with TX Text Control .NET Server. Each invoice contains nested customer/contact/address objects and an `Items` array. The Word template repeats its detail table row with a `txmb_Items` bookmark.

All company names, people, addresses, amounts, and documents in this sample are synthetic.

[Read the tutorial](https://www.textcontrol.com/blog/2026/12/18/csharp-word-mail-merge-json-invoices-nested-data/).

## Prerequisites

- TX Text Control .NET Server / Core SDK 34.0.5 and its appropriate development or trial license
- .NET 10 SDK
- Visual Studio 2026 or the .NET CLI

Configure the [Text Control private NuGet feed](https://docs.textcontrol.com/tx-text-control-dotnet-server/installation/nuget/private-feed/) using your licensed account. No product binaries, credentials, or license files are included. The project pins `TXTextControl.TextControl.Core.SDK` to `34.0.5`.

The sample was executed on Windows x64. For other platforms, follow the product's platform-specific deployment and native dependency instructions.

## Run

From the repository root:

```powershell
dotnet restore TXTextControl.MailMerge.JsonInvoices.slnx
dotnet run --project TXTextControl.MailMerge.JsonInvoices.csproj
```

The application loads the copied `Data/invoices.json` and `Templates/invoice-template.docx` from its build output, then writes four documents into `Output` in the current working directory:

| Invoice | Customer | Item rows | Subtotal | Tax | Total |
| --- | --- | ---: | ---: | ---: | ---: |
| INV-2026-1201 | Alpine Retail | 3 | $2,273.00 | $227.30 | $2,500.30 |
| INV-2026-1202 | Northwind Services | 2 | $700.00 | $56.00 | $756.00 |

To supply another dataset, output directory, or template:

```powershell
dotnet run --project TXTextControl.MailMerge.JsonInvoices.csproj -- Data/invoices.json Output Templates/invoice-template.docx
```

All paths you supply are resolved from the current working directory. Running the same invoice numbers again replaces their output files. The template is loaded afresh for each invoice; it is never overwritten by the application.

## Sample documents

- [Editable Word template](Templates/invoice-template.docx)
- [JSON dataset](Data/invoices.json)
- [Invoice 1201 DOCX](Examples/INV-2026-1201.docx) and [PDF](Examples/INV-2026-1201.pdf)
- [Invoice 1202 DOCX](Examples/INV-2026-1202.docx) and [PDF](Examples/INV-2026-1202.pdf)
- [Verification summary](Examples/verification.json)

`Examples` contains checked-in reference output; `Output` is ignored by Git and holds the documents generated on your machine.

## Design or modify the template in Word

1. Use real MERGEFIELD fields: Insert, Quick Parts, Field, MergeField. Typing guillemets around a name creates ordinary text, not a merge field. Press Alt+F9 to inspect field codes.
2. Name root fields `InvoiceNumber`, `InvoiceDate`, and `DueDate`.
3. Use dotted paths for the customer, for example `Customer.Name`, `Customer.Contact.Name`, and `Customer.Address.Street`.
4. Create an item table with one header row and one detail row. The detail row contains `Description`, `Quantity`, `UnitPrice`, and `LineTotal`.
5. Select the complete detail row and add a bookmark named `txmb_Items`. Keep the header and totals outside it. TX Text Control loads this bookmark as the `Items` merge block when `LoadSubTextParts = true`.
6. Put `Subtotal`, `TaxRate`, `TaxAmount`, and `GrandTotal` outside the item block. Mark the table header as a repeating header for multi-page invoices.

Visible placeholders such as `«Qty»`, `«City»`, and `«PostalCode»` are shortened display labels. Their actual field names are `Quantity`, `Customer.Address.City`, and `Customer.Address.PostalCode`.

The template contains standard Word field switches for dates and numbers. `ApplyFieldFormats` also explicitly applies the formats by field name, including fields in headers, footers, and text frames. `MailMerge` uses invariant data parsing and US English output. This example invoices in USD; the currency symbol is a display choice, not currency conversion.

## Data and totals

The input is an array of invoices. Each C# invoice is serialized back to a single JSON object for `MergeJsonData`, retaining its nested objects and item array, and adding the computed numeric totals. The template does not calculate the accounting values.

Amounts use `decimal`. The sample rounds every `Quantity * UnitPrice` line to two decimal places using `MidpointRounding.AwayFromZero`, sums the rounded lines, rounds tax on that subtotal, then adds tax. Replace this illustrative policy and rate with your application's accounting rules.

`InvoiceValidator` checks every record before output begins, including required customer information, unique filename-safe invoice numbers, nonempty valid item lists, dates, and a fractional tax rate from 0 to 1. Engine or file errors return exit code 1. An error after earlier invoices have been written does not roll those files back.

## Verification

The checked-in output was generated by the actual Core SDK. Checks verified:

- 3 and 2 detail rows in the two DOCX files;
- customer isolation and removal of merge fields;
- dates, amounts, and totals in both PDFs;
- a separate 45-item fixture across multiple pages, with every item occurring once and repeating headers;
- a decimal midpoint case: 3 × 0.335 → line 1.01, tax 0.10, total 1.11;
- missing customer data, duplicate invoice numbers, and empty item lists rejected before output.

See the [MailMerge guide](https://docs.textcontrol.com/tx-text-control-dotnet-server/overview/components/mailmerge/), [merge field formats](https://docs.textcontrol.com/tx-text-control-dotnet-server/mail-merge/fields/), and [merge blocks](https://docs.textcontrol.com/tx-text-control-dotnet-server/mail-merge/blocks/).

## License

The sample code and synthetic documents use the MIT license. TX Text Control is a separately licensed commercial product.
