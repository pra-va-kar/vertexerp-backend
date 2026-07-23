using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class RemovedRemarksfromEmployeeLeave : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "EmployeeLeaves");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "e4909188-5dc0-4c76-863c-3cf70705c84b", "AQAAAAIAAYagAAAAEIOUyvqWTO5oY5wj9dKiJr4pA/UA43PS6KBv2v+b7yB/U4q60rolRpXP7JCrruvTGQ==", new DateTimeOffset(new DateTime(2024, 10, 9, 18, 45, 49, 298, DateTimeKind.Unspecified).AddTicks(95), new TimeSpan(0, 0, 0, 0, 0)), "ca639685-f8a2-48e0-83b7-3d28b880043b" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "EmployeeLeaves",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "c4067fc6-b784-4938-9494-97fd225d5efa", "AQAAAAIAAYagAAAAEDBfQgJ3Ptzxt0zO4dDEIS1NxdlMk292B1QA1t7WyrDa1uGB0vQbttwldyHsFlqQ+A==", new DateTimeOffset(new DateTime(2024, 10, 8, 15, 58, 31, 605, DateTimeKind.Unspecified).AddTicks(7366), new TimeSpan(0, 0, 0, 0, 0)), "271f647b-e84a-4fe8-b30d-0caf786a832b" });
        }
    }
}
