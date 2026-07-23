using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeLeaveRequestTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FromDate",
                table: "EmployeeLeaves");

            migrationBuilder.DropColumn(
                name: "ToDate",
                table: "EmployeeLeaves");

            migrationBuilder.CreateTable(
                name: "EmployeeLeaveDates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeLeaveId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeLeaveDates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeLeaveDates_EmployeeLeaves_EmployeeLeaveId",
                        column: x => x.EmployeeLeaveId,
                        principalTable: "EmployeeLeaves",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "db34ac2a-0873-4295-b65b-7b1affa2c7d9", "AQAAAAIAAYagAAAAEJE6lSEMMUSjj2W/ew4Ono8ebKeYIud5tAC6e7OT5rqCrof4IhhNluST/xyWXa/Zmw==", new DateTimeOffset(new DateTime(2025, 1, 6, 12, 7, 10, 156, DateTimeKind.Unspecified).AddTicks(4995), new TimeSpan(0, 0, 0, 0, 0)), "23aefc48-3c9b-4a0a-b1bd-5c6a38a8d01f" });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLeaveDates_EmployeeLeaveId",
                table: "EmployeeLeaveDates",
                column: "EmployeeLeaveId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeLeaveDates");

            migrationBuilder.AddColumn<DateOnly>(
                name: "FromDate",
                table: "EmployeeLeaves",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<DateOnly>(
                name: "ToDate",
                table: "EmployeeLeaves",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "dae37d6a-7871-4d3e-af66-d54f1716adb4", "AQAAAAIAAYagAAAAEBzDot2OmmieMmwEFxt8ThVgZ2dr1FP2tfIGHxSuyb50OqQEbJF+nCnnPmvzRj7Qvw==", new DateTimeOffset(new DateTime(2025, 1, 3, 12, 18, 38, 92, DateTimeKind.Unspecified).AddTicks(3371), new TimeSpan(0, 0, 0, 0, 0)), "15cf8991-51a7-4940-a849-72213a4e98fa" });
        }
    }
}
