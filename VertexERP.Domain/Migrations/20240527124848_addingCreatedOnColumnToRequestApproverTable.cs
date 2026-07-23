using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class addingCreatedOnColumnToRequestApproverTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "PurchaseRequestApprovals",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1c770f67-029a-474e-9aa3-7ad6fe9796b3", "AQAAAAIAAYagAAAAEMmkOaRhP60caIYcoYhgd2WiKPyaInGvxbPjgQbEaZTzbtutitvyj2PHmOtxqYKPDg==", "476d6412-8eee-4f02-a797-1dd8496dec64" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "PurchaseRequestApprovals");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "807266cb-a975-4c1a-adcd-88de3e524007", "AQAAAAIAAYagAAAAENVe9sh7tlxN8Gk+I8CckxedCBk08MT15Hdv5t1L3mvPmjRwkoBoMuJSJkQh3dXGsQ==", "2df04f65-1c26-4e17-aca1-5b8616d4a281" });
        }
    }
}
