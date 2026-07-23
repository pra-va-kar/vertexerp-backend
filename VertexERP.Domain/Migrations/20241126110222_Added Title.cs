using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class AddedTitle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "HolidayAllocations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "e4500f27-cfa0-4f0d-adc2-d13eba9c0657", "AQAAAAIAAYagAAAAEMNzoDCOday00VnINMR7Kxu6SEVvzg8T2mUedgDhzUBp/K3QTgQiaLwUvBbDPreyjw==", new DateTimeOffset(new DateTime(2024, 11, 26, 11, 2, 21, 303, DateTimeKind.Unspecified).AddTicks(6491), new TimeSpan(0, 0, 0, 0, 0)), "61a5f88b-2140-4f64-a247-daabdd0102f6" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                table: "HolidayAllocations");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "8b9ce11c-9750-4f08-bd76-7223eba76512", "AQAAAAIAAYagAAAAEDk9mXSFvs2KPrMFXq87gWD98h87L7rgCqpvPvzrwSzBd1Z/9adi8DfhDlQkVcd9NA==", new DateTimeOffset(new DateTime(2024, 11, 22, 13, 1, 6, 318, DateTimeKind.Unspecified).AddTicks(5889), new TimeSpan(0, 0, 0, 0, 0)), "1ca6a7e9-d316-4836-8f2e-bdbea4bc92c1" });
        }
    }
}
