using Foxoft;
using Foxoft.Models;
using Microsoft.EntityFrameworkCore;

internal static class BonusPaymentTests
{
    public static void Run()
    {
        var options = new DbContextOptionsBuilder<subContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var db = new subContext(options);
        db.Database.EnsureCreated();

        const string claim = FormPaymentDetail.BonusClaim;
        Check(db.DcClaims.Any(x => x.ClaimCode == claim && x.CategoryId == 21), "Payment permission");
        Check(db.TrRoleClaims.Single(x => x.ClaimCode == claim).RoleCode == "Admin", "Separate Admin permission");
        Check(db.TrRoleClaims.Any(x => x.ClaimCode == "BonusPayment" && x.RoleCode == "Cashier"), "Card permission preserved");

        Authorization.UserName = "operator";
        Authorization.OfficeCode = "ofs01";
        Authorization.StoreCode = "MGZ01";
        const string customer = "customer";
        var cardId = Guid.NewGuid();
        db.DcLoyaltyCards.Add(new DcLoyaltyCard
        {
            LoyaltyCardId = cardId, CurrAccCode = customer, CardNumber = "12345", RowVersion = [1]
        });
        db.TrLoyaltyTxns.Add(new TrLoyaltyTxn
        {
            LoyaltyCardId = cardId, CurrAccCode = customer, TxnType = LoyaltyTxnType.Earn,
            Amount = 20m, RowVersion = [1]
        });
        Check(FormPaymentDetail.GetPaymentLineDefaults(db, true).Type == PaymentType.Bonus, "Bonus with default settings");
        db.DcPaymentMethods.Add(new DcPaymentMethod
        {
            PaymentMethodId = 80, PaymentTypeCode = PaymentType.Bonus, PaymentMethodDesc = "Bonus", IsDefault = true
        });
        db.SaveChanges();

        var receipt = FormPaymentDetail.CreatePaymentHeader("PA-1", false);
        var invoicePayment = FormPaymentDetail.CreatePaymentHeader("PA-2", false);
        invoicePayment.InvoiceHeaderId = Guid.NewGuid();
        invoicePayment.TrPaymentLines.Add(new TrPaymentLine
        {
            PaymentTypeCode = PaymentType.Bonus, CurrencyCode = "AZN", PaymentMethodId = 80, Payment = 2m
        });
        Check(FormPaymentDetail.GetPaymentLineDefaults(db, false) == (PaymentType.Cash, 1), "Regular receipt defaults");
        var bonus = FormPaymentDetail.CreatePaymentHeader("PA-3", true);
        bonus.CurrAccCode = customer;
        var defaults = FormPaymentDetail.GetPaymentLineDefaults(db, true);
        Check(defaults == (PaymentType.Bonus, 80), "Bonus payment type and method");
        var line = new TrPaymentLine
        {
            PaymentTypeCode = defaults.Type, PaymentMethodId = defaults.MethodId, CurrencyCode = "AZN", Payment = 35m
        };
        bonus.TrPaymentLines.Add(line);
        Check(FormPaymentDetail.IsValidBonusPayment(bonus), "Standalone payment");
        Check(!FormPaymentDetail.IsValidBonusPayment(invoicePayment), "Card redemption is not a standalone payment");
        bonus.InvoiceHeaderId = Guid.NewGuid();
        Check(!FormPaymentDetail.IsValidBonusPayment(bonus), "Reject invoice link");
        bonus.InvoiceHeaderId = null;
        line.PaymentTypeCode = PaymentType.Cash;
        Check(!FormPaymentDetail.IsValidBonusPayment(bonus), "Reject cash line");
        line.PaymentTypeCode = PaymentType.Bonus;
        line.CashRegisterCode = "KASSA01";
        Check(!FormPaymentDetail.IsValidBonusPayment(bonus), "Reject cash register");
        line.CashRegisterCode = null;
        line.TrLoyaltyTxn = new TrLoyaltyTxn();
        Check(!FormPaymentDetail.IsValidBonusPayment(bonus), "Reject card transaction");
        line.TrLoyaltyTxn = null!;

        db.TrPaymentHeaders.AddRange(receipt, invoicePayment, bonus);
        db.SaveChanges();
        db.ChangeTracker.Clear();
        var saved = FormPaymentDetail.FilterPaymentHeaders(db.TrPaymentHeaders, true)
            .Include(x => x.TrPaymentLines.OrderBy(line => line.CreatedDate))
                .ThenInclude(line => line.TrLoyaltyTxn)
            .Single();
        Check(saved.PaymentHeaderId == bonus.PaymentHeaderId && FormPaymentDetail.IsValidBonusPayment(saved), "Reopen bonus payment");
        Check(FormPaymentDetail.FilterPaymentHeaders(db.TrPaymentHeaders, false).Count() == 2, "Regular and invoice payments");
        CheckBalance();
        saved.TrPaymentLines.Single().Payment = -5m;
        db.SaveChanges();
        CheckBalance();
        db.TrPaymentHeaders.Remove(saved);
        db.SaveChanges();
        CheckBalance();
        Console.WriteLine("Bonus payment tests passed.");

        void CheckBalance()
        {
            var entry = db.TrLoyaltyTxns.AsNoTracking().Single(x => x.LoyaltyCardId == cardId);
            Check(entry.TxnType == LoyaltyTxnType.Earn && entry.Amount == 20m, "Unchanged card balance");
        }
    }

    private static void Check(bool condition, string scenario)
    {
        if (!condition)
            throw new InvalidOperationException(scenario);
    }
}
