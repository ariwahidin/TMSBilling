using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TMSBilling.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentNumberSequence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TRC_PAYMENT_SEQUENCE",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentType = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    PaymentYear = table.Column<int>(type: "int", nullable: false),
                    LastNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRC_PAYMENT_SEQUENCE", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TRC_PAYMENT_SEQUENCE_PaymentType_PaymentYear",
                table: "TRC_PAYMENT_SEQUENCE",
                columns: new[] { "PaymentType", "PaymentYear" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TRC_PAYMENT_SEQUENCE");
        }
    }
}
