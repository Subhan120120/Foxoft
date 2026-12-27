using Foxoft;
using Foxoft.Models;
using Foxoft.Models.Entity.Report;
using Microsoft.EntityFrameworkCore;
using System.Xml.Serialization;

internal static class ReportCustomizationTests
{
    public static void Run()
    {
        var options = new DbContextOptionsBuilder<subContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var db = new subContext(options);

        // InMemory does not enforce foreign keys, so check the mapping explicitly.
        var foreignKeys = db.Model.FindEntityType(typeof(TrReportCustomization))!.GetForeignKeys();
        if (foreignKeys.Single().PrincipalEntityType.ClrType != typeof(DcReport))
            throw new Exception("Report designs should require only the report as a parent.");

        Authorization.UserName = "admin";
        db.TrReportCustomizations.Add(new TrReportCustomization
        {
            ReportId = 1,
            UserName = Authorization.UserName,
            ReportCustomizationDesc = "Test",
            ReportDesignFileName = "Test.repx"
        });
        db.SaveChanges();
        db.ChangeTracker.Clear();
        var design = db.TrReportCustomizations.Single(x => x.ReportId == 1 && x.UserName == "admin");
        if (design.ReportDesignFileName != "Test.repx" || db.DcCurrAccs.Any())
            throw new Exception("Admin must be able to save a design without a counterparty.");

        var serializer = new XmlSerializer(typeof(List<TrReportCustomization>));
        using var xml = new StringWriter();
        serializer.Serialize(xml, new List<TrReportCustomization> { design });
        using var saved = new StringReader(xml.ToString());
        var selection = ((List<TrReportCustomization>)serializer.Deserialize(saved)!).Single();
        if (selection.UserName != "admin" || selection.ReportCustomizationId != design.ReportCustomizationId)
            throw new Exception("The saved report selection must retain its owner and ID.");

        Console.WriteLine("Report customization tests passed.");
    }
}
