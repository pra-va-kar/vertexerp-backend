using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_Status_In_Reviews_And_AssetRequestLogs_Removed_NextReviewDate_From_Emoloyee_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NextReviewDate",
                table: "Employees");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Reviews",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "AssetRequestLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "503f63de-16ba-4f22-83ee-fdf2d4907b65", "AQAAAAIAAYagAAAAEIK2az86qPMXSrtn56V3ma0U/Qa2rmU3LYKqvkAjbav8I/BgMJKrI5ins2JClX9XBg==", new DateTimeOffset(new DateTime(2024, 12, 26, 16, 22, 19, 923, DateTimeKind.Unspecified).AddTicks(5201), new TimeSpan(0, 0, 0, 0, 0)), "8995ce90-88fe-4664-9024-e6cab62852bb" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "AssetRequestLogs");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "NextReviewDate",
                table: "Employees",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "7276844f-ad61-4e2c-9ff7-2b5a4ae11560", "AQAAAAIAAYagAAAAECc3mfmnxVubGzxKa4ldDlQcQK7DSdP0o9SCd5sbMSMlY96LOtDfz1lVZdkLCIverg==", new DateTimeOffset(new DateTime(2024, 12, 18, 16, 42, 26, 670, DateTimeKind.Unspecified).AddTicks(9954), new TimeSpan(0, 0, 0, 0, 0)), "84eef826-2723-4d45-8f42-2c6c47ea8493" });
        }
    }
}
