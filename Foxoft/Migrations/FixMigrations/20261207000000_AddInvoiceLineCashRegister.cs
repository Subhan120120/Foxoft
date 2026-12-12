using Foxoft.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Foxoft.Migrations.FixMigrations
{
    [DbContext(typeof(subContext))]
    [Migration("20261207000000_AddInvoiceLineCashRegister")]
    public partial class AddInvoiceLineCashRegister : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CashRegisterCode", table: "TrInvoiceLines", type: "nvarchar(30)", nullable: true);

            // Expense payments use the invoice line ID as the payment line ID. Older
            // rows without a payment (e.g. zero amounts) can share a known single register.
            migrationBuilder.Sql("""
                WITH ExpensePayments AS (
                    SELECT ph.InvoiceHeaderId, pl.PaymentLineId, pl.CashRegisterCode
                    FROM TrPaymentHeaders ph
                    JOIN TrPaymentLines pl ON pl.PaymentHeaderId = ph.PaymentHeaderId
                    JOIN TrInvoiceHeaders ih ON ih.InvoiceHeaderId = ph.InvoiceHeaderId
                    WHERE ih.ProcessCode IN ('EX', 'EI')
                ), SingleRegister AS (
                    SELECT InvoiceHeaderId, CashRegisterCode = MIN(CashRegisterCode)
                    FROM ExpensePayments
                    GROUP BY InvoiceHeaderId
                    HAVING COUNT(DISTINCT CashRegisterCode) = 1
                )
                UPDATE il SET CashRegisterCode = COALESCE(p.CashRegisterCode, s.CashRegisterCode)
                FROM TrInvoiceLines il
                LEFT JOIN ExpensePayments p ON p.InvoiceHeaderId = il.InvoiceHeaderId AND p.PaymentLineId = il.InvoiceLineId
                LEFT JOIN SingleRegister s ON s.InvoiceHeaderId = il.InvoiceHeaderId
                WHERE p.CashRegisterCode IS NOT NULL OR s.CashRegisterCode IS NOT NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_TrInvoiceLines_CashRegisterCode", table: "TrInvoiceLines", column: "CashRegisterCode");
            migrationBuilder.AddForeignKey(
                name: "FK_TrInvoiceLines_DcCurrAccs_CashRegisterCode",
                table: "TrInvoiceLines", column: "CashRegisterCode",
                principalTable: "DcCurrAccs", principalColumn: "CurrAccCode", onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_TrInvoiceLines_DcCurrAccs_CashRegisterCode", table: "TrInvoiceLines");
            migrationBuilder.DropIndex(name: "IX_TrInvoiceLines_CashRegisterCode", table: "TrInvoiceLines");
            migrationBuilder.DropColumn(name: "CashRegisterCode", table: "TrInvoiceLines");
        }
    }
}
