using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class added_IsDeleted_column_In_Designation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Designations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "c10c2b41-4930-4220-8091-0f78784f4b53", "AQAAAAIAAYagAAAAEIMI7p1w5fIGiHev1Yy8JPX1X3acn1uzgP6uzs18OuSDlbD151UEgsPiw0k1Y33ZzQ==", new DateTimeOffset(new DateTime(2024, 11, 5, 10, 20, 6, 516, DateTimeKind.Unspecified).AddTicks(5838), new TimeSpan(0, 0, 0, 0, 0)), "fe6bdf71-ce21-43a0-8af8-a4b6466e9234" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Designations");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "ca0443e2-6d69-4a40-9a34-230f1cb1e619", "AQAAAAIAAYagAAAAEE3BBmHmNCFJUcmGg9XKS2xM6Z8/G965yWwwhoYqArhpmXvxzMGRVs7ZF2r7jUHtEw==", new DateTimeOffset(new DateTime(2024, 10, 30, 8, 15, 8, 684, DateTimeKind.Unspecified).AddTicks(5334), new TimeSpan(0, 0, 0, 0, 0)), "12c496c0-b1b8-45e4-930d-b2a749c3764f" });
        }
    }
}
