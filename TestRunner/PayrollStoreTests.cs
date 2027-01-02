using Foxoft.AppCode;
using Foxoft;
using Foxoft.Models;
using Foxoft.Models.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Update;
using System.Text;

internal static class PayrollStoreTests
{
    public static void Run()
    {
        var options = new DbContextOptionsBuilder<subContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var db = new subContext(options);
        db.Database.EnsureCreated();

        var employee = db.DcCurrAccs.Single(x => x.CurrAccCode == "C-000001");
        var period = new DcPayrollPeriod { Id = Guid.NewGuid(), PeriodYear = 2026, PeriodMonth = 12 };
        db.DcPayrollPeriods.Add(period);
        var item = new PayrollWizardEmployeeVM
        {
            CurrAccCode = employee.CurrAccCode,
            StoreCode = db.DcCurrAccs.Single(x => x.CurrAccTypeCode == CurrAccType.Store).CurrAccCode
        };
        var payroll = FormPayrollWizard.CreatePayrollHeader(item, period.Id);
        if (payroll.StoreCode != item.StoreCode || payroll.CurrAccCode != item.CurrAccCode ||
            payroll.PayrollPeriodId != period.Id || payroll.Id == Guid.Empty)
            throw new Exception("The wizard must set the selected store before tracking a new payroll.");
        CheckInsert(payroll);
        CheckPayrollEdit(employee, period.Id);

        item.StoreCode = "";
        if (EntityValidationHelper.TryValidate(FormPayrollWizard.CreatePayrollHeader(item, period.Id), out _))
            throw new Exception("A payroll must have a store.");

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

    private static void CheckPayrollEdit(DcCurrAcc employee, Guid periodId)
    {
        var payroll = new TrPayrollHeader
        {
            Id = Guid.NewGuid(), CurrAccCode = employee.CurrAccCode, PayrollPeriodId = periodId,
            Lines = { new TrPayrollLine { PayrollItemType = PayrollItemType.Salary, Amount = 100m, CurrencyCode = "AZN" } }
        };
        if (FormPayrollEdit.TryPreparePayroll(payroll, null, out _))
            throw new Exception("An empty store must stop confirmation before either INSERT.");

        payroll.StoreCode = employee.StoreCode;
        if (!FormPayrollEdit.TryPreparePayroll(payroll, null, out _) || payroll.StoreCode != employee.StoreCode)
            throw new Exception("The editor must retain the employee's store when the lookup is empty.");
        if (!FormPayrollEdit.TryPreparePayroll(payroll, "MGZ02", out _) || payroll.StoreCode != "MGZ02")
            throw new Exception("The selected payroll store must override the employee's store.");

        var line = payroll.Lines.Single();
        if (line.Id == Guid.Empty || line.PayrollHeaderId != payroll.Id)
            throw new Exception("The payroll line must reference the confirmed header.");
        CheckInsert(payroll);
    }

    private static void CheckInsert(TrPayrollHeader payroll)
    {
        // Generate the SQL Server command offline. InMemory alone cannot verify its column list.
        using var db = new subContext(new DbContextOptionsBuilder<subContext>().UseSqlServer().Options);
        db.TrPayrollHeaders.Add(payroll);
        var adapter = db.GetService<IUpdateAdapterFactory>().Create();
        var commands = db.GetService<ICommandBatchPreparer>().BatchCommands(adapter.GetEntriesToSave(), adapter)
            .SelectMany(batch => batch.ModificationCommands).ToList();
        var command = commands.First();
        if (command.TableName != "TrPayrollHeaders" || commands.Count != 1 + payroll.Lines.Count ||
            commands.Skip(1).Any(line => line.TableName != "TrPayrollLines" ||
                !line.ColumnModifications.Any(c => c.IsWrite && c.ColumnName == "PayrollHeaderId" && Equals(c.Value, payroll.Id))))
            throw new Exception("The payroll header must precede all dependent line inserts.");
        var sql = new StringBuilder();
        db.GetService<IUpdateSqlGenerator>().AppendInsertOperation(sql, command, 0);
        if (!sql.ToString().Contains("[StoreCode]") ||
            !command.ColumnModifications.Any(c => c.IsWrite && c.ColumnName == "StoreCode" && Equals(c.Value, payroll.StoreCode)))
            throw new Exception("The payroll INSERT must include the selected StoreCode.");
    }
}
