using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class UserCreationChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BankAccountName",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ReviewDate",
                table: "Employees",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "b4b14eaa-af52-44f9-a9d5-a4a26a07a0da", "AQAAAAIAAYagAAAAEMWFgbeZNF38f97pHoWgG994N+bdHGM0MRlWhASf8cWVYG36aVU9t90PyPo3zSEzpA==", new DateTimeOffset(new DateTime(2024, 11, 27, 9, 29, 37, 939, DateTimeKind.Unspecified).AddTicks(6694), new TimeSpan(0, 0, 0, 0, 0)), "a9be167e-5f7f-4080-8edb-b93cfd17bdbd" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankAccountName",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ReviewDate",
                table: "Employees");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "e4500f27-cfa0-4f0d-adc2-d13eba9c0657", "AQAAAAIAAYagAAAAEMNzoDCOday00VnINMR7Kxu6SEVvzg8T2mUedgDhzUBp/K3QTgQiaLwUvBbDPreyjw==", new DateTimeOffset(new DateTime(2024, 11, 26, 11, 2, 21, 303, DateTimeKind.Unspecified).AddTicks(6491), new TimeSpan(0, 0, 0, 0, 0)), "61a5f88b-2140-4f64-a247-daabdd0102f6" });
        }
    }
}
