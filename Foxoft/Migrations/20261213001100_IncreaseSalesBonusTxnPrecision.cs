using Foxoft.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Foxoft.Migrations
{
    [DbContext(typeof(subContext))]
    [Migration("20261213001100_IncreaseSalesBonusTxnPrecision")]
    public partial class IncreaseSalesBonusTxnPrecision : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ChangePrecision(migrationBuilder, "decimal(20,4)", "decimal(18,2)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ChangePrecision(migrationBuilder, "decimal(18,2)", "decimal(20,4)");
        }

        private static void ChangePrecision(MigrationBuilder migrationBuilder, string type, string oldType)
        {
            foreach (string column in new[] { "Amount", "BaseAmount" })
            {
                migrationBuilder.AlterColumn<decimal>(
                    name: column,
                    table: "TrSalesBonusTxns",
                    type: type,
                    nullable: false,
                    oldClrType: typeof(decimal),
                    oldType: oldType);
            }
        }
    }
}
