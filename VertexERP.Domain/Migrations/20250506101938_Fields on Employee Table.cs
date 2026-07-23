using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class FieldsonEmployeeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsExitFeedbackInitiated",
                table: "Employees",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsReferenceMaterialCompleted",
                table: "Employees",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "JobDescription",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "287f3f7f-969e-47a3-9344-fa6fd7c74783", "AQAAAAIAAYagAAAAEIiNCxTZ2iQ1yvBO4/VjkOkQIjZYH3gfel6rY2NDMSV7f5cWPOAE119gA8G/jrs7GQ==", new DateTimeOffset(new DateTime(2025, 5, 6, 10, 19, 37, 345, DateTimeKind.Unspecified).AddTicks(3912), new TimeSpan(0, 0, 0, 0, 0)), "00f42bca-f82a-45a2-94e5-8d3ce7c75ea3" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsExitFeedbackInitiated",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "IsReferenceMaterialCompleted",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "JobDescription",
                table: "Employees");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "ef12cad8-9666-40d4-8421-e42ef1af69c8", "AQAAAAIAAYagAAAAEHGZO+xu7RC6X4W8dAmkNCBKMZzWwrkhdjI+IlZ/RJP1HTMnP7yd1ksH/TxRIaXUjQ==", new DateTimeOffset(new DateTime(2025, 5, 5, 14, 34, 32, 771, DateTimeKind.Unspecified).AddTicks(4360), new TimeSpan(0, 0, 0, 0, 0)), "31311ab0-9c74-462b-a913-ddb335cd98be" });
        }
    }
}
