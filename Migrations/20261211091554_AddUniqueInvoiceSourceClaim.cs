using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TMSBilling.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueInvoiceSourceClaim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsClaimed",
                table: "TRC_INVOICE_SOURCE",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "UX_TRC_INVOICE_SOURCE_CLAIM",
                table: "TRC_INVOICE_SOURCE",
                columns: new[] { "InvoiceType", "SourceType", "SourceKey" },
                unique: true,
                filter: "[IsClaimed] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_TRC_INVOICE_SOURCE_CLAIM",
                table: "TRC_INVOICE_SOURCE");

            migrationBuilder.DropColumn(
                name: "IsClaimed",
                table: "TRC_INVOICE_SOURCE");
        }
    }
}
