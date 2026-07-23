using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class convert_SelfScore_SupervisorScore_From_int_to_decimal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "SupervisorScore",
                table: "PerformanceEvaluations",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "SelfScore",
                table: "PerformanceEvaluations",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "17da7a4b-311e-4abe-af91-4f59dc82c7de", "AQAAAAIAAYagAAAAELlzmDerShRn6oqBccX4YHJZvXUoTv6q76Ttu3wv9xWQaQWkI1/RqbLBsEDQ/8JFOA==", new DateTimeOffset(new DateTime(2025, 4, 10, 15, 31, 55, 969, DateTimeKind.Unspecified).AddTicks(9159), new TimeSpan(0, 0, 0, 0, 0)), "e72c6fa0-ee12-4d9b-83df-f6847ed71bda" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "SupervisorScore",
                table: "PerformanceEvaluations",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "SelfScore",
                table: "PerformanceEvaluations",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "6095d033-c655-4eca-bb1e-3c3609d0819f", "AQAAAAIAAYagAAAAEM4srSUUxPcfQZy5GI/ENoHJvyisxzx8rPGtPISi5l9IGBP22nTxDUViR2++y9J8Ag==", new DateTimeOffset(new DateTime(2025, 4, 8, 8, 24, 16, 195, DateTimeKind.Unspecified).AddTicks(8889), new TimeSpan(0, 0, 0, 0, 0)), "b18addb8-fb82-4cae-8deb-7bcf081a995a" });
        }
    }
}
