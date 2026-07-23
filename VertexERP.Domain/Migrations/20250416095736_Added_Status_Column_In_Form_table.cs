using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_Status_Column_In_Form_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Forms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "aa357f11-ad77-4371-bbba-110876842be3", "AQAAAAIAAYagAAAAEKD3ghsk4DnRI3JydDTPVkQ0CJ8ippbyo0nvgbA/EQ4fhLNhVb78EjhUlKAF5l2L4A==", new DateTimeOffset(new DateTime(2025, 4, 16, 9, 57, 34, 708, DateTimeKind.Unspecified).AddTicks(5071), new TimeSpan(0, 0, 0, 0, 0)), "324f54c0-57a3-4f20-9c10-c9db798d8662" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Forms");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "17da7a4b-311e-4abe-af91-4f59dc82c7de", "AQAAAAIAAYagAAAAELlzmDerShRn6oqBccX4YHJZvXUoTv6q76Ttu3wv9xWQaQWkI1/RqbLBsEDQ/8JFOA==", new DateTimeOffset(new DateTime(2025, 4, 10, 15, 31, 55, 969, DateTimeKind.Unspecified).AddTicks(9159), new TimeSpan(0, 0, 0, 0, 0)), "e72c6fa0-ee12-4d9b-83df-f6847ed71bda" });
        }
    }
}
