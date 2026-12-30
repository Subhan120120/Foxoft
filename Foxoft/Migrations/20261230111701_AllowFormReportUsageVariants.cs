using Foxoft.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Foxoft.Migrations
{
    [DbContext(typeof(subContext))]
    [Migration("20261230111701_AllowFormReportUsageVariants")]
    public partial class AllowFormReportUsageVariants : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey("PK_TrFormReports", "TrFormReports");

            migrationBuilder.AddColumn<int>(
                name: "FormReportId",
                table: "TrFormReports",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey("PK_TrFormReports", "TrFormReports", "FormReportId");

            migrationBuilder.CreateIndex(
                name: "IX_TrFormReports_FormCode_ReportId_UseReportAs",
                table: "TrFormReports",
                columns: new[] { "FormCode", "ReportId", "UseReportAs" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex("IX_TrFormReports_FormCode_ReportId_UseReportAs", "TrFormReports");
            migrationBuilder.DropPrimaryKey("PK_TrFormReports", "TrFormReports");
            migrationBuilder.DropColumn("FormReportId", "TrFormReports");
            migrationBuilder.AddPrimaryKey("PK_TrFormReports", "TrFormReports", new[] { "FormCode", "ReportId" });
        }
    }
}
