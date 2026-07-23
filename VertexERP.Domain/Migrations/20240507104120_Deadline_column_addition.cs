using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Deadline_column_addition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "PurchaseRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AddColumn<DateOnly>(
                name: "Deadline",
                table: "PurchaseRequests",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8c765265-ce46-42da-b2a9-fc5fec831a74", "AQAAAAIAAYagAAAAEF0aQpCi17o60JIRWRpW1O8XcJnV4xwR0SuT23zXBmgSfZ1j656H55M2eDXXeaiEBw==", "fc3d6adb-841b-436d-95be-601d73ce7402" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Deadline",
                table: "PurchaseRequests");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "PurchaseRequests",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2043b5f0-ffac-421f-9564-1f049e00bcfb", "AQAAAAIAAYagAAAAEMiJuRLR1GTi4uSAJNh5Whz/CLV0qVHi2ZWNyC/Gqx3M3uumATF19EsIfWM86/9afg==", "6a05d381-42b6-4e2b-9ba7-6a0867d2a351" });
        }
    }
}
