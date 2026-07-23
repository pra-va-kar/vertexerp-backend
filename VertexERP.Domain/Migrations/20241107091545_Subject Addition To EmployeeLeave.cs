using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class SubjectAdditionToEmployeeLeave : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "EmployeeLeaves",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "1f731574-4d32-4f4a-9583-027efbe850ed", "AQAAAAIAAYagAAAAEBbiNpoIu/Ptj4RTyWunkucl19lW+RVpIUzNF/l50Cv+d9NvFh5b8RHQTojPm372aw==", new DateTimeOffset(new DateTime(2024, 11, 7, 9, 15, 44, 119, DateTimeKind.Unspecified).AddTicks(4484), new TimeSpan(0, 0, 0, 0, 0)), "574caa17-00ac-4fd3-9d20-b3058e979edb" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Subject",
                table: "EmployeeLeaves");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "c10c2b41-4930-4220-8091-0f78784f4b53", "AQAAAAIAAYagAAAAEIMI7p1w5fIGiHev1Yy8JPX1X3acn1uzgP6uzs18OuSDlbD151UEgsPiw0k1Y33ZzQ==", new DateTimeOffset(new DateTime(2024, 11, 5, 10, 20, 6, 516, DateTimeKind.Unspecified).AddTicks(5838), new TimeSpan(0, 0, 0, 0, 0)), "fe6bdf71-ce21-43a0-8af8-a4b6466e9234" });
        }
    }
}
