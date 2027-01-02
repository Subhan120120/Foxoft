using Foxoft.Models;
using System;
using System.Linq;

namespace Foxoft
{
    public static class EmployeeContractExtensions
    {
        public static (decimal BaseSalary, string CurrencyCode) GetEffectiveSalary(this TrEmployeeContract contract, DateTime date, string defaultCurrency = "AZN")
            => contract.GetEffectiveSalaryForPeriod(date, date, defaultCurrency);

        public static (decimal BaseSalary, string CurrencyCode) GetEffectiveSalaryForPeriod(this TrEmployeeContract contract, DateTime periodStart, DateTime periodEnd, string defaultCurrency = "AZN")
        {
            var activeAddendum = contract?.Addenda?
                .Where(a => a.StartDate.Date <= periodEnd.Date && (a.EndDate == null || a.EndDate.Value.Date >= periodStart.Date))
                .MaxBy(a => a.StartDate);

            if (activeAddendum == null)
                return (0, defaultCurrency);

            string currency = string.IsNullOrEmpty(activeAddendum.CurrencyCode) ? defaultCurrency : activeAddendum.CurrencyCode.Trim();
            return (activeAddendum.BaseSalary, currency);
        }
    }
}
