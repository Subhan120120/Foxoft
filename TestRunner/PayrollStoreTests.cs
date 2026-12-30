using Foxoft.AppCode;
using Foxoft.Models;
using Microsoft.EntityFrameworkCore;

internal static class PayrollStoreTests
{
    public static void Run()
    {
        var options = new DbContextOptionsBuilder<subContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var db = new subContext(options);
        db.Database.EnsureCreated();

        var employee = db.DcCurrAccs.Single(x => x.CurrAccCode == "C-000001");
        var payroll = new TrPayrollHeader
        {
            Id = Guid.NewGuid(),
            CurrAccCode = employee.CurrAccCode,
            PayrollPeriod = new DcPayrollPeriod { PeriodYear = 2026, PeriodMonth = 12 }
        };
        if (EntityValidationHelper.TryValidate(payroll, out _))
            throw new Exception("A payroll must have a store.");

        payroll.StoreCode = db.DcCurrAccs.Single(x => x.CurrAccTypeCode == CurrAccType.Store).CurrAccCode;
        db.TrPayrollHeaders.Add(payroll);
        db.SaveChanges();
        var newStore = new DcCurrAcc
        {
            CurrAccCode = "MGZ02", CurrAccTypeCode = CurrAccType.Store,
            StoreCode = "MGZ02", OfficeCode = employee.OfficeCode
        };
        db.DcCurrAccs.Add(newStore);
        employee.StoreCode = newStore.CurrAccCode;
        db.SaveChanges();
        db.ChangeTracker.Clear();

        var saved = db.TrPayrollHeaders.Include(x => x.DcStore).Include(x => x.DcCurrAcc).Single();
        if (saved.DcCurrAcc.StoreCode != "MGZ02" || saved.DcStore.CurrAccCode != "MGZ01")
            throw new Exception("Moving the employee must preserve the original payroll store.");

        var keys = db.Model.FindEntityType(typeof(TrPayrollHeader))!.GetForeignKeys()
            .Where(x => x.PrincipalEntityType.ClrType == typeof(DcCurrAcc)).ToList();
        if (keys.Count != 2 || keys.Any(x => !x.IsRequired || x.DeleteBehavior != DeleteBehavior.Restrict))
            throw new Exception("Employee and store must both be required and protected from deletion.");

        foreach (int id in new[] { 10, 11, 13, 15 })
        {
            string query = db.DcReports.Single(x => x.ReportId == id).ReportQuery!;
            if (!query.Contains("prh.StoreCode", StringComparison.OrdinalIgnoreCase))
                throw new Exception($"Report {id} must use the payroll store.");
        }

        Console.WriteLine("Payroll store tests passed.");
    }
}
