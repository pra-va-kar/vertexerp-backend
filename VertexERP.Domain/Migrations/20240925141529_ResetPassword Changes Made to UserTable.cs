using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class ResetPasswordChangesMadetoUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasTempPasswordChanged",
                table: "AspNetUsers",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordResetToken",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PasswordResetTokenSentAt",
                table: "AspNetUsers",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "HasTempPasswordChanged", "PasswordHash", "PasswordResetToken", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "a569d289-4979-4ed2-8cf8-305001cb2afb", null, "AQAAAAIAAYagAAAAEGniRbBAiw4nQGTtxUxkj/ZL9rhYt/rh30suG6/n0Y1rzqTECBMcqNUHy1J32HnjKQ==", null, new DateTimeOffset(new DateTime(2024, 9, 25, 14, 15, 28, 457, DateTimeKind.Unspecified).AddTicks(9139), new TimeSpan(0, 0, 0, 0, 0)), "8e3a7104-ef3e-405a-ac93-3a6813fe0117" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasTempPasswordChanged",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PasswordResetToken",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PasswordResetTokenSentAt",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2cb7514d-ce20-4d92-ac7d-2732f2a23d40", "AQAAAAIAAYagAAAAEFQSf9VcJf6zbGq24BxKQz8BA7HRO0TGfqA3ytor0NibG3LWSrZX4O+/RGFn032bEQ==", "4c396191-b37b-455d-87f1-a47bdd3dfb5a" });
        }
    }
}
