using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class PurchaseRequestApprover_Status : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "PurchaseRequestApprovals");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "PurchaseRequestApprovals",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "82fcaf5a-1817-49bb-94bc-98813fb58096", "AQAAAAIAAYagAAAAELAkwwxiGTb/OznP6J3o5tdyRxZxXJBDG5IngSIkPn+mzXprk6eUYlZIsNLx3R5ktA==", "0dddbf6c-b975-4063-b4b6-13941aae65cf" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "PurchaseRequestApprovals");

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "PurchaseRequestApprovals",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "603b295a-f35d-461b-b982-ee143085c433", "AQAAAAIAAYagAAAAEAbyCdxcj/zUX9xS6O/JxAQD46O8+vTVkT4dFgGe7JUhsFQhP2IAAe9umqJTkVwC2A==", "2eb80b13-5ca8-4def-a5c9-0a14b8420d7f" });
        }
    }
}
