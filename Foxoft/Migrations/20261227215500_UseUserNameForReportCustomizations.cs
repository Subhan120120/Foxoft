using Foxoft.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Foxoft.Migrations
{
    [DbContext(typeof(subContext))]
    [Migration("20261227215500_UseUserNameForReportCustomizations")]
    public partial class UseUserNameForReportCustomizations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrReportCustomizations_DcCurrAccs_CurrAccCode",
                table: "TrReportCustomizations");

            migrationBuilder.RenameColumn(
                name: "CurrAccCode",
                table: "TrReportCustomizations",
                newName: "UserName");

            migrationBuilder.RenameIndex(
                name: "IX_TrReportCustomizations_CurrAccCode",
                table: "TrReportCustomizations",
                newName: "IX_TrReportCustomizations_UserName");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "TrReportCustomizations",
                newName: "CurrAccCode");

            migrationBuilder.RenameIndex(
                name: "IX_TrReportCustomizations_UserName",
                table: "TrReportCustomizations",
                newName: "IX_TrReportCustomizations_CurrAccCode");

            migrationBuilder.AddForeignKey(
                name: "FK_TrReportCustomizations_DcCurrAccs_CurrAccCode",
                table: "TrReportCustomizations",
                column: "CurrAccCode",
                principalTable: "DcCurrAccs",
                principalColumn: "CurrAccCode",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
