using Foxoft;
using Foxoft.Models;

internal static class PayrollSalaryTests
{
    public static void Run()
    {
        var contract = new TrEmployeeContract
        {
            StartDate = new(2026, 9, 30),
            Addenda =
            {
                new() { StartDate = new(2026, 9, 30), EndDate = new DateTime(2026, 10, 31), BaseSalary = 750m, CurrencyCode = "AZN" },
                new() { StartDate = new(2026, 11, 1), EndDate = new DateTime(2026, 11, 16), BaseSalary = 800m, CurrencyCode = "AZN" }
            }
        };

        if (contract.GetEffectiveSalaryForPeriod(new(2026, 12, 1), new(2026, 12, 31)) != (0m, "AZN"))
            throw new Exception("Expired addenda must not supply a salary for December.");

        if (contract.GetEffectiveSalaryForPeriod(new(2026, 11, 1), new(2026, 11, 30)) != (800m, "AZN"))
            throw new Exception("A salary valid for part of November must still apply to November.");

        if (contract.GetEffectiveSalary(new(2026, 11, 16, 18, 0, 0)) != (800m, "AZN") ||
            contract.GetEffectiveSalary(new(2026, 11, 17)) != (0m, "AZN"))
            throw new Exception("The salary must apply through the end date only.");

        contract.Addenda.Add(new() { StartDate = new(2027, 1, 1), BaseSalary = 900m, CurrencyCode = "EUR" });
        if (contract.GetEffectiveSalary(new(2026, 12, 31), "USD") != (0m, "USD") ||
            contract.GetEffectiveSalary(new(2027, 1, 1)) != (900m, "EUR"))
            throw new Exception("An open-ended addendum must apply only from its start date.");

        Console.WriteLine("Payroll salary tests passed.");
    }
}
