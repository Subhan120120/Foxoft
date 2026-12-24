using Foxoft.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Foxoft.Migrations
{
    [DbContext(typeof(subContext))]
    [Migration("20261224160000_AddBonusPaymentDetailClaim")]
    public partial class AddBonusPaymentDetailClaim : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM dbo.DcClaims WHERE ClaimCode = N'BonusPaymentDetail')
                    INSERT INTO dbo.DcClaims (ClaimCode, ClaimDesc, ClaimTypeId, CategoryId)
                    VALUES (N'BonusPaymentDetail', N'Bonus Ödənişi', 1, 21);

                IF EXISTS (SELECT 1 FROM dbo.DcRoles WHERE RoleCode = N'Admin')
                    AND NOT EXISTS (SELECT 1 FROM dbo.TrRoleClaims WHERE RoleCode = N'Admin' AND ClaimCode = N'BonusPaymentDetail')
                    INSERT INTO dbo.TrRoleClaims (RoleCode, ClaimCode)
                    VALUES (N'Admin', N'BonusPaymentDetail');
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM dbo.TrRoleClaims WHERE ClaimCode = N'BonusPaymentDetail';
                DELETE FROM dbo.DcClaims WHERE ClaimCode = N'BonusPaymentDetail';
                """);
        }
    }
}
