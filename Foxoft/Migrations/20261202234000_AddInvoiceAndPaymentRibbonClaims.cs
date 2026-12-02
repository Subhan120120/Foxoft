using Foxoft.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Foxoft.Migrations
{
    [DbContext(typeof(subContext))]
    [Migration("20261202234000_AddInvoiceAndPaymentRibbonClaims")]
    public partial class AddInvoiceAndPaymentRibbonClaims : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM dbo.DcClaims WHERE ClaimCode = N'InvoicePrintFast')
    INSERT INTO dbo.DcClaims (ClaimCode, ClaimDesc, ClaimTypeId, CategoryId)
    VALUES (N'InvoicePrintFast', N'Faktura Sürətli Çap Et', 1, 2);

IF NOT EXISTS (SELECT 1 FROM dbo.DcClaims WHERE ClaimCode = N'InvoiceWhatsapp')
    INSERT INTO dbo.DcClaims (ClaimCode, ClaimDesc, ClaimTypeId, CategoryId)
    VALUES (N'InvoiceWhatsapp', N'Faktura WhatsApp Göndər', 1, 2);

IF NOT EXISTS (SELECT 1 FROM dbo.DcClaims WHERE ClaimCode = N'InvoicePictures')
    INSERT INTO dbo.DcClaims (ClaimCode, ClaimDesc, ClaimTypeId, CategoryId)
    VALUES (N'InvoicePictures', N'Faktura Şəkilləri', 1, 2);

IF NOT EXISTS (SELECT 1 FROM dbo.DcClaims WHERE ClaimCode = N'InvoiceSalesman')
    INSERT INTO dbo.DcClaims (ClaimCode, ClaimDesc, ClaimTypeId, CategoryId)
    VALUES (N'InvoiceSalesman', N'Faktura Satıcı', 1, 2);

IF NOT EXISTS (SELECT 1 FROM dbo.DcClaims WHERE ClaimCode = N'InvoiceSumSameProducts')
    INSERT INTO dbo.DcClaims (ClaimCode, ClaimDesc, ClaimTypeId, CategoryId)
    VALUES (N'InvoiceSumSameProducts', N'Eyni Məhsulları Birləşdir', 1, 2);

IF NOT EXISTS (SELECT 1 FROM dbo.DcClaims WHERE ClaimCode = N'PaymentPrintFast')
    INSERT INTO dbo.DcClaims (ClaimCode, ClaimDesc, ClaimTypeId, CategoryId)
    VALUES (N'PaymentPrintFast', N'Ödəniş Sürətli Çap Et', 1, 21);

IF NOT EXISTS (SELECT 1 FROM dbo.DcClaims WHERE ClaimCode = N'PaymentWhatsapp')
    INSERT INTO dbo.DcClaims (ClaimCode, ClaimDesc, ClaimTypeId, CategoryId)
    VALUES (N'PaymentWhatsapp', N'Ödəniş WhatsApp Göndər', 1, 21);

IF EXISTS (SELECT 1 FROM dbo.DcRoles WHERE RoleCode = N'Admin')
BEGIN
    INSERT INTO dbo.TrRoleClaims (RoleCode, ClaimCode)
    SELECT N'Admin', c.ClaimCode
    FROM dbo.DcClaims c
    WHERE c.ClaimCode IN (
        N'InvoicePrintFast',
        N'InvoiceWhatsapp',
        N'InvoicePictures',
        N'InvoiceSalesman',
        N'InvoiceSumSameProducts',
        N'PaymentPrintFast',
        N'PaymentWhatsapp'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.TrRoleClaims rc
        WHERE rc.RoleCode = N'Admin' AND rc.ClaimCode = c.ClaimCode
    );
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE FROM dbo.TrRoleClaims
WHERE ClaimCode IN (
    N'InvoicePrintFast',
    N'InvoiceWhatsapp',
    N'InvoicePictures',
    N'InvoiceSalesman',
    N'InvoiceSumSameProducts',
    N'PaymentPrintFast',
    N'PaymentWhatsapp'
);

DELETE FROM dbo.DcClaims
WHERE ClaimCode IN (
    N'InvoicePrintFast',
    N'InvoiceWhatsapp',
    N'InvoicePictures',
    N'InvoiceSalesman',
    N'InvoiceSumSameProducts',
    N'PaymentPrintFast',
    N'PaymentWhatsapp'
);
");
        }
    }
}
