using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TMSBilling.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentNumberSequence1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PaymentYear",
                table: "TRC_PAYMENT_SEQUENCE",
                newName: "InvoiceYear");

            migrationBuilder.RenameColumn(
                name: "PaymentType",
                table: "TRC_PAYMENT_SEQUENCE",
                newName: "InvoiceType");

            migrationBuilder.RenameIndex(
                name: "IX_TRC_PAYMENT_SEQUENCE_PaymentType_PaymentYear",
                table: "TRC_PAYMENT_SEQUENCE",
                newName: "IX_TRC_PAYMENT_SEQUENCE_InvoiceType_InvoiceYear");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InvoiceYear",
                table: "TRC_PAYMENT_SEQUENCE",
                newName: "PaymentYear");

            migrationBuilder.RenameColumn(
                name: "InvoiceType",
                table: "TRC_PAYMENT_SEQUENCE",
                newName: "PaymentType");

            migrationBuilder.RenameIndex(
                name: "IX_TRC_PAYMENT_SEQUENCE_InvoiceType_InvoiceYear",
                table: "TRC_PAYMENT_SEQUENCE",
                newName: "IX_TRC_PAYMENT_SEQUENCE_PaymentType_PaymentYear");
        }
    }
}
