using Foxoft.Models;
using Foxoft.Properties;
using System;
using Microsoft.EntityFrameworkCore;

namespace Foxoft.AppCode.Services
{
    public sealed class PaymentService
    {
        private readonly EfMethods _ef;
        private readonly DcProcess _process;

        public PaymentService(DcProcess process)
        {
            _ef = new EfMethods();
            _process = process ?? throw new ArgumentNullException(nameof(process));
        }

        public void RebuildPaymentsFromInvoice(subContext db, TrInvoiceHeader invoice)
        {
            var invoiceLines = db.TrInvoiceLines.AsNoTracking()
                .Include(x => x.DcCashRegister)
                .Where(x => x.InvoiceHeaderId == invoice.InvoiceHeaderId && x.NetAmount != 0)
                .ToList();

            var paymentHeader = db.TrPaymentHeaders.Include(x => x.TrPaymentLines)
                .FirstOrDefault(x => x.InvoiceHeaderId == invoice.InvoiceHeaderId);
            if (paymentHeader == null)
            {
                paymentHeader = BuildPaymentHeaderDefaults(invoice, Authorization.CurrAccCode);
                paymentHeader.DocumentNumber = _ef.GetNextDocNum(true, "PA", nameof(TrPaymentHeader.DocumentNumber),
                    nameof(subContext.TrPaymentHeaders), 6);
                paymentHeader.Description = invoice.Description;
                paymentHeader.TerminalId = invoice.TerminalId;
                db.TrPaymentHeaders.Add(paymentHeader);
            }
            paymentHeader.StoreCode = invoice.StoreCode;

            var existingLines = paymentHeader.TrPaymentLines.ToDictionary(x => x.PaymentLineId);
            bool outgoingPayment = CustomExtensions.DirectionIsIn(invoice.ProcessCode) == true;
            var methodByType = invoiceLines.Select(x => x.DcCashRegister?.CashRegPaymentTypeCode ?? PaymentType.Cash)
                .Distinct().ToDictionary(type => type, type => EfMethods.SelectDefaultPaymentMethodId(db, type));

            foreach (TrInvoiceLine invoiceLine in invoiceLines)
            {
                var paymentType = invoiceLine.DcCashRegister?.CashRegPaymentTypeCode ?? PaymentType.Cash;
                if (!existingLines.Remove(invoiceLine.InvoiceLineId, out var paymentLine))
                {
                    paymentLine = new TrPaymentLine
                    {
                        PaymentHeaderId = paymentHeader.PaymentHeaderId,
                        PaymentLineId = invoiceLine.InvoiceLineId,
                        CreatedUserName = Authorization.CurrAccCode
                    };
                    db.TrPaymentLines.Add(paymentLine);
                }

                paymentLine.CashRegisterCode = invoiceLine.CashRegisterCode;
                paymentLine.PaymentTypeCode = paymentType;
                paymentLine.PaymentMethodId = methodByType[paymentType];
                paymentLine.Payment = outgoingPayment ? -invoiceLine.NetAmount : invoiceLine.NetAmount;
                paymentLine.CurrencyCode = invoiceLine.CurrencyCode;
                paymentLine.ExchangeRate = invoiceLine.ExchangeRate;
                paymentLine.LineDescription = invoiceLine.LineDescription;
            }
            db.TrPaymentLines.RemoveRange(existingLines.Values);
        }

        /// <summary>SavePayment
        /// Label-lar üçün ödənilmiş məbləğləri qaytarır.
        /// (Səndəki CalcPaidAmount logic eyni)
        /// </summary>
        public PaidSummary GetPaidSummary(Guid invoiceHeaderId, string currAccCode, int processDir)
        {
            int sign = (processDir == 1) ? -1 : 1;

            decimal cash = _ef.SelectPaymentLinesCashSumByInvoice(invoiceHeaderId, currAccCode) * sign;
            decimal cashless = _ef.SelectPaymentLinesCashlessSumByInvoice(invoiceHeaderId, currAccCode) * sign;
            decimal loyalty = _ef.SelectPaymentLinesLoyaltySumByInvoice(invoiceHeaderId, currAccCode) * sign;
            decimal total = _ef.SelectPaymentLinesSumByInvoice(invoiceHeaderId, currAccCode) * sign;

            return new PaidSummary(
                Cash: Math.Round(cash, 2),
                Cashless: Math.Round(cashless, 2),
                Loyalty: Math.Round(loyalty, 2),
                Total: Math.Round(total, 2),
                CurrencyCode: Settings.Default.AppSetting.LocalCurrencyCode
            );
        }

        private TrPaymentHeader BuildPaymentHeaderDefaults(TrInvoiceHeader invoice, string userName)
        {
            var ph = new TrPaymentHeader
            {
                PaymentHeaderId = Guid.NewGuid(),
                CurrAccCode = invoice.CurrAccCode,
                ProcessCode = _process.ProcessCode,
                CreatedUserName = userName,
                OfficeCode = invoice.OfficeCode,
                StoreCode = invoice.StoreCode,
                IsMainTF = true,
                DocumentDate = invoice.DocumentDate,
                DocumentTime = invoice.DocumentTime,
                InvoiceHeaderId = invoice.InvoiceHeaderId,
                OperationDate = invoice.DocumentDate,
                OperationTime = invoice.DocumentTime,
                PaymentKindId = PaymentKind.Invoice
            };

            return ph;
        }
    }

    public sealed record PaidSummary(
        decimal Cash,
        decimal Cashless,
        decimal Loyalty,
        decimal Total,
        string CurrencyCode
    );
}
