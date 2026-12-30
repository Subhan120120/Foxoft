using System.Text.Json;
using Foxoft.AppCode.Service;
using Foxoft.Models;
using Foxoft.Models.ViewModel;
using Microsoft.EntityFrameworkCore;

internal static class InvoiceOcrTests
{
    public static void Run()
    {
        var dbOptions = new DbContextOptionsBuilder<subContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var db = new subContext(dbOptions);
        var options = new Foxoft.Models.ProductMatchOptions();
        const string washer = "Paltaryuyan maşın LG n";
        const string fridge = "Soyuducu LG n";
        (string Model, string Name, int Qty, string Catalog, bool Review)[] rows =
        [
            ("F2Y2HYP6J.AMBQME3", washer, 19, "LG F2Y2HYP6J.AMBPMER", true),
            ("F2Y2HYP65.AGWQME2", washer, 10, "LG F2Y2HYP65.AGWQME2", false),
            ("GN-C752HQCM.ADSQMER", fridge, 10, "LG GN-C752HQCM.ADSQMER", false),
            ("GR-F589BLCM.APZQMER", fridge, 5, "LG GR-F589BLCM.APZQMER", false),
            ("F2V9GW9P.ABLPMER", washer, 20, "LG F2V9GW9P.ABLPCOM SUSE QAPAQ QRAFIT", true)
        ];
        for (int i = 0; i < rows.Length; i++)
            AddProduct($"P-{i}", rows[i].Catalog);
        AddProduct("GENERIC", washer);
        AddProduct("OTHER", "LG GX-C752HQCM.ADSQMER");
        db.TrProductBarcodes.Add(new TrProductBarcode { Barcode = "1234567890123", BarcodeTypeCode = "1", ProductCode = "P-1" });
        db.SaveChanges();

        foreach (string mode in new[] { "code", "name", "both" })
        {
            var lines = rows.Select((r, i) => new
            {
                lineNumber = i + 1,
                productCode = mode == "name" ? null : r.Model,
                productName = mode == "code" ? r.Name : $"{r.Model} {r.Name}",
                qty = r.Qty
            });
            string content = JsonSerializer.Serialize(new { lines });
            string response = JsonSerializer.Serialize(new { choices = new[] { new { message = new { content } } } });
            var result = InvoiceOcrService.ParseOpenAiResponse(response);
            InvoiceOcrProductMatcher.MatchLines(db, result.Lines, options);
            Check(result.Lines.Count == rows.Length, "Missing rows");
            for (int i = 0; i < rows.Length; i++)
            {
                var line = result.Lines[i];
                var expected = rows[i];
                Check(line.OcrProductName == $"{expected.Model} {expected.Name}" && line.Qty == expected.Qty,
                    $"{mode} row {i + 1} extraction");
                Check(line.MatchedProductCode == $"P-{i}" && line.RequiresModelReview == expected.Review &&
                    line.IsMatched != expected.Review, $"{mode} row {i + 1} match");
                if (expected.Review)
                    Check(line.MatchStatus == Foxoft.Properties.Resources.Form_InvoiceWizard_StatusReviewModel,
                        $"{mode} row {i + 1} model review status");
            }
        }

        AddProduct("VARIANT", "LG F2Y2HYP6J.ABCDEFG");
        db.SaveChanges();
        var ambiguous = new InvoiceOcrLineVM { OcrProductName = $"F2Y2HYP6J.AMBQME3 {washer}", MatchedProductCode = "GENERIC" };
        var unknown = new InvoiceOcrLineVM { OcrProductName = $"F2Y2HYP6X.AMBQME3 {washer}" };
        var normalized = new InvoiceOcrLineVM { OcrProductName = "LG gn–c752hqcm . adsqmer" };
        var barcode = new InvoiceOcrLineVM { OcrProductName = rows[2].Model, OcrBarcode = "1234567890123" };
        var sku = new InvoiceOcrLineVM { OcrProductCode = "P-3", OcrProductName = washer };
        InvoiceOcrProductMatcher.MatchLines(db, [ambiguous, unknown, normalized, barcode, sku], options);
        Check(ambiguous.MatchedProductCode == null && !ambiguous.RequiresModelReview, "Ambiguous suffix");
        Check(unknown.MatchedProductCode == null, "Unknown model matched a generic product");
        Check(normalized.MatchedProductCode == "P-2", "Case, dash and spacing");
        Check(barcode.MatchedProductCode == "P-1" && sku.MatchedProductCode == "P-3", "Barcode and SKU precedence");

        var split = InvoiceProductModel.Resolve($"F2Y2HYP6J {washer}", rows[0].Model);
        Check(split.Name == $"{rows[0].Model} {washer}", "Missing suffix restored only once");
        string fullName = $"{rows[1].Model} {washer}";
        Check(InvoiceProductModel.Resolve(fullName, "SKU-12345").Name == fullName, "Separate supplier code");
        Check(InvoiceProductModel.Resolve(washer, "123456").Name == washer, "Numeric stock code");
        Check(InvoiceProductModel.Resolve(fullName, "F2Y2HYP65").Model?.Text == rows[1].Model, "Keep full suffix");
        var baseOnly = new InvoiceOcrLineVM { OcrProductName = "LG GN-C752HQCM" };
        var generic = new InvoiceOcrLineVM { OcrProductName = washer };
        InvoiceOcrProductMatcher.MatchLines(db, [baseOnly, generic], options);
        Check(baseOnly.MatchedProductCode == "P-2" && baseOnly.RequiresModelReview, "Unique base only");
        Check(generic.MatchedProductCode == "GENERIC", "Standard name matching");
        InvoiceOcrProductMatcher.MatchLines(db, [baseOnly], options, [2]);
        Check(baseOnly.MatchedProductCode == null && !baseOnly.RequiresModelReview, "Product type and stale rematch");

        AddProduct("EXACT", "LG F2Y2HYP6J.AMBQME3");
        db.SaveChanges();
        InvoiceOcrProductMatcher.MatchLines(db, [ambiguous], options);
        Check(ambiguous.IsMatched && ambiguous.MatchedProductCode == "EXACT", "Full model takes precedence");
        Console.WriteLine("Invoice OCR tests passed.");

        void AddProduct(string code, string name) =>
            db.DcProducts.Add(new DcProduct { ProductCode = code, ProductDesc = name, ProductTypeCode = 1 });
    }

    private static void Check(bool passed, string scenario)
    {
        if (!passed)
            throw new InvalidOperationException(scenario);
    }
}
