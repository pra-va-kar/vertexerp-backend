using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Changes_PurchaseRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "Specification",
                table: "PurchaseRequests");

            migrationBuilder.AlterColumn<string>(
                name: "Attachment",
                table: "PurchaseRequests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "PurchaseRequestItems",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6a9fab86-720d-4492-87cb-4929499ba588", "AQAAAAIAAYagAAAAEN6Ef/2B/tPO4S5vk2fOTRsZvPpApzYjEvWTuIcc17PKUiDdz3mIQi/VvL10Cu1F0Q==", "17ef6abe-4474-43f8-9b92-1a1dfa5742f0" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "PurchaseRequestItems");

            migrationBuilder.AlterColumn<string>(
                name: "Attachment",
                table: "PurchaseRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "PurchaseRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "PurchaseRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Specification",
                table: "PurchaseRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9407a483-43ab-4705-b0bb-0a7bef65bd7e", "AQAAAAIAAYagAAAAEADsPyGMGLFVqywhmY2RblvO85ftCGBZrv5aLJG9uoVnESqfE5MDC/CoRjPdU67wug==", "d79ede21-d7fb-4358-8895-09e4b182f295" });
        }
    }
}
