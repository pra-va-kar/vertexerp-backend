using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Biometrictables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EnrollId",
                table: "Employees",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BiometricSyncLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiometricSyncLogs", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "40d792d9-9b1f-4c9b-9c91-e81757bfa06f", "AQAAAAIAAYagAAAAED+cDQau5QLIyIzE4C2uwLL38b66CSKIHHj/kGcZBzcZ2CrMVekwNHBB0mb+ql/Cwg==", new DateTimeOffset(new DateTime(2024, 12, 25, 15, 20, 54, 841, DateTimeKind.Unspecified).AddTicks(8954), new TimeSpan(0, 0, 0, 0, 0)), "83db9ac9-22fa-41e7-9547-f017765ca6ef" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BiometricSyncLogs");

            migrationBuilder.DropColumn(
                name: "EnrollId",
                table: "Employees");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "7276844f-ad61-4e2c-9ff7-2b5a4ae11560", "AQAAAAIAAYagAAAAECc3mfmnxVubGzxKa4ldDlQcQK7DSdP0o9SCd5sbMSMlY96LOtDfz1lVZdkLCIverg==", new DateTimeOffset(new DateTime(2024, 12, 18, 16, 42, 26, 670, DateTimeKind.Unspecified).AddTicks(9954), new TimeSpan(0, 0, 0, 0, 0)), "84eef826-2723-4d45-8f42-2c6c47ea8493" });
        }
    }
}
