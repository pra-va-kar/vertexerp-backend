using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class IsDeletedonWorkShift : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Workshifts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "7276844f-ad61-4e2c-9ff7-2b5a4ae11560", "AQAAAAIAAYagAAAAECc3mfmnxVubGzxKa4ldDlQcQK7DSdP0o9SCd5sbMSMlY96LOtDfz1lVZdkLCIverg==", new DateTimeOffset(new DateTime(2024, 12, 18, 16, 42, 26, 670, DateTimeKind.Unspecified).AddTicks(9954), new TimeSpan(0, 0, 0, 0, 0)), "84eef826-2723-4d45-8f42-2c6c47ea8493" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Workshifts");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "0da965bf-b36b-457d-864d-d660fa6064b2", "AQAAAAIAAYagAAAAEAh4PryZf0W6nGl+Czh1xQVeWaeIB2QaqhdVk+2awQpkyFY4pXH8VH3Mu118bY5shQ==", new DateTimeOffset(new DateTime(2024, 12, 5, 12, 27, 6, 405, DateTimeKind.Unspecified).AddTicks(7860), new TimeSpan(0, 0, 0, 0, 0)), "df61459a-f13b-4a5f-9744-fdf1d4818de9" });
        }
    }
}
