using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_HalfDayShift_Column_In_EmployeeLeave_Table_And_Changed_Int_To_Decimal_For_TotalDays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "TotalDays",
                table: "EmployeeLeaves",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "HalfDayShift",
                table: "EmployeeLeaves",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "87e669f3-8052-4e53-a82b-2736eb73ec59", "AQAAAAIAAYagAAAAEFvMUMaDoAKw7hLrKIhpb+aKdOXB6Fpo2l/cMTxwap8dniTBZ2+a8TJG8202jS+Okg==", new DateTimeOffset(new DateTime(2024, 12, 30, 15, 16, 13, 396, DateTimeKind.Unspecified).AddTicks(9271), new TimeSpan(0, 0, 0, 0, 0)), "b5bf9067-8562-4971-9ab2-758e1a19a338" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HalfDayShift",
                table: "EmployeeLeaves");

            migrationBuilder.AlterColumn<int>(
                name: "TotalDays",
                table: "EmployeeLeaves",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "503f63de-16ba-4f22-83ee-fdf2d4907b65", "AQAAAAIAAYagAAAAEIK2az86qPMXSrtn56V3ma0U/Qa2rmU3LYKqvkAjbav8I/BgMJKrI5ins2JClX9XBg==", new DateTimeOffset(new DateTime(2024, 12, 26, 16, 22, 19, 923, DateTimeKind.Unspecified).AddTicks(5201), new TimeSpan(0, 0, 0, 0, 0)), "8995ce90-88fe-4664-9024-e6cab62852bb" });
        }
    }
}
