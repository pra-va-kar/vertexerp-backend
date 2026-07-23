using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Improvementsinworkshift : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workshifts_Employees_EmployeeId",
                table: "Workshifts");

            migrationBuilder.DropIndex(
                name: "IX_Workshifts_EmployeeId",
                table: "Workshifts");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "Workshifts");

            migrationBuilder.AddColumn<int>(
                name: "WorkshiftId",
                table: "Employees",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "c4067fc6-b784-4938-9494-97fd225d5efa", "AQAAAAIAAYagAAAAEDBfQgJ3Ptzxt0zO4dDEIS1NxdlMk292B1QA1t7WyrDa1uGB0vQbttwldyHsFlqQ+A==", new DateTimeOffset(new DateTime(2024, 10, 8, 15, 58, 31, 605, DateTimeKind.Unspecified).AddTicks(7366), new TimeSpan(0, 0, 0, 0, 0)), "271f647b-e84a-4fe8-b30d-0caf786a832b" });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_WorkshiftId",
                table: "Employees",
                column: "WorkshiftId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Workshifts_WorkshiftId",
                table: "Employees",
                column: "WorkshiftId",
                principalTable: "Workshifts",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Workshifts_WorkshiftId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_WorkshiftId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "WorkshiftId",
                table: "Employees");

            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "Workshifts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "f9ccae2c-9b12-4523-909f-b60d279cc6f0", "AQAAAAIAAYagAAAAEDnrqpPfn2/+NbK4eTMZ89BgcCkRl2zqZcZiuR0lqiEhDV09TOwiQPniLvwniQz4eA==", new DateTimeOffset(new DateTime(2024, 10, 8, 15, 46, 4, 427, DateTimeKind.Unspecified).AddTicks(9303), new TimeSpan(0, 0, 0, 0, 0)), "e21be109-4adb-41c2-9a60-ae4a94fd25e9" });

            migrationBuilder.CreateIndex(
                name: "IX_Workshifts_EmployeeId",
                table: "Workshifts",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshifts_Employees_EmployeeId",
                table: "Workshifts",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
