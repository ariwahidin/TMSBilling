using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using TMSBilling.Data;

#nullable disable

namespace TMSBilling.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261217010000_AddJobIdSequence")]
    public partial class AddJobIdSequence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TRC_JOB_SEQUENCE",
                columns: table => new
                {
                    PrefixMonth = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    LastNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRC_JOB_SEQUENCE", x => x.PrefixMonth);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "TRC_JOB_SEQUENCE");
        }
    }
}
