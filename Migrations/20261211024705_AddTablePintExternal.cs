using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TMSBilling.Migrations
{
    /// <inheritdoc />
    public partial class AddTablePintExternal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TRC_ROUTE_PLAN_EXTERNAL_H",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ROUTE_PLAN_ID = table.Column<int>(type: "int", nullable: false),
                    EXTERNAL_FLEET_TASK_ID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    STATUS_RAW_TYPE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    STATUS_NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VEHICLE_EXTERNAL_ID = table.Column<int>(type: "int", nullable: true),
                    VEHICLE_LICENSE_PLATE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DRIVER_EXTERNAL_ID = table.Column<int>(type: "int", nullable: true),
                    DRIVER_NAME = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DRIVER_PHONE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PHONE_NUMBER = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EXPECTED_DEPARTURE_ON = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ESTIMATED_ARRIVAL_ON = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ACTUAL_DEPARTURE_ON = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ACTUAL_ARRIVAL_ON = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    AUTOCOMPLETE_SOURCE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NOTE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CREATED_ON_EXTERNAL = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CREATED_BY_EXTERNAL = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    UPDATED_ON_EXTERNAL = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UPDATED_BY_EXTERNAL = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    RESPONSE_JSON = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FETCHED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRC_ROUTE_PLAN_EXTERNAL_H", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TRC_ROUTE_PLAN_EXTERNAL_H_TRC_ROUTE_PLAN_H_ROUTE_PLAN_ID",
                        column: x => x.ROUTE_PLAN_ID,
                        principalTable: "TRC_ROUTE_PLAN_H",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TRC_ROUTE_PLAN_EXTERNAL_POINTS",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EXTERNAL_HEADER_ID = table.Column<long>(type: "bigint", nullable: false),
                    ROUTE_PLAN_STOP_ID = table.Column<int>(type: "int", nullable: false),
                    EXTERNAL_POINT_ID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PLAN_SEQUENCE = table.Column<int>(type: "int", nullable: false),
                    ACTUAL_SEQUENCE = table.Column<int>(type: "int", nullable: true),
                    EXTERNAL_TYPE = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    STATUS_RAW_TYPE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    STATUS_NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    STATUS_BACKGROUND_COLOR = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    STATUS_FOREGROUND_COLOR = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ADDRESS_ID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ADDRESS_TYPE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ADDRESS_NAME = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ADDRESS_FULL_NAME = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GEOLOCATION_TYPE = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LATITUDE = table.Column<double>(type: "float", nullable: true),
                    LONGITUDE = table.Column<double>(type: "float", nullable: true),
                    GEOFENCE_RADIUS = table.Column<int>(type: "int", nullable: true),
                    ACTIVITY_RAW_TYPE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ACTIVITY_NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TARGET_TIME_ARRIVAL = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TARGET_TIME_DEPARTURE = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ACTUAL_TIME_ARRIVAL = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ACTUAL_TIME_DEPARTURE = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SERVICE_TIME = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ACTUAL_SERVICE_TIME = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ESTIMATED_DURATION = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ESTIMATED_DISTANCE = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ACTUAL_DISTANCE = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NOTE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_TARGET_TIME_EXISTS = table.Column<bool>(type: "bit", nullable: true),
                    IS_TARGET_TIME_REASONABLE = table.Column<bool>(type: "bit", nullable: true),
                    RESPONSE_JSON = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FETCHED_AT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRC_ROUTE_PLAN_EXTERNAL_POINTS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TRC_ROUTE_PLAN_EXTERNAL_POINTS_TRC_ROUTE_PLAN_EXTERNAL_H_EXTERNAL_HEADER_ID",
                        column: x => x.EXTERNAL_HEADER_ID,
                        principalTable: "TRC_ROUTE_PLAN_EXTERNAL_H",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TRC_ROUTE_PLAN_EXTERNAL_POINTS_TRC_ROUTE_PLAN_STOPS_ROUTE_PLAN_STOP_ID",
                        column: x => x.ROUTE_PLAN_STOP_ID,
                        principalTable: "TRC_ROUTE_PLAN_STOPS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TRC_ROUTE_PLAN_EXTERNAL_H_ROUTE_PLAN_ID",
                table: "TRC_ROUTE_PLAN_EXTERNAL_H",
                column: "ROUTE_PLAN_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TRC_ROUTE_PLAN_EXTERNAL_POINTS_EXTERNAL_HEADER_ID",
                table: "TRC_ROUTE_PLAN_EXTERNAL_POINTS",
                column: "EXTERNAL_HEADER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TRC_ROUTE_PLAN_EXTERNAL_POINTS_EXTERNAL_POINT_ID",
                table: "TRC_ROUTE_PLAN_EXTERNAL_POINTS",
                column: "EXTERNAL_POINT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TRC_ROUTE_PLAN_EXTERNAL_POINTS_ROUTE_PLAN_STOP_ID",
                table: "TRC_ROUTE_PLAN_EXTERNAL_POINTS",
                column: "ROUTE_PLAN_STOP_ID",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TRC_ROUTE_PLAN_EXTERNAL_POINTS");

            migrationBuilder.DropTable(
                name: "TRC_ROUTE_PLAN_EXTERNAL_H");
        }
    }
}
