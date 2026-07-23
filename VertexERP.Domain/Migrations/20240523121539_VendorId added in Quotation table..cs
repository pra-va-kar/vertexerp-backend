using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class VendorIdaddedinQuotationtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VendorEmail",
                table: "Quotations");

            migrationBuilder.DropColumn(
                name: "VendorName",
                table: "Quotations");

            migrationBuilder.DropColumn(
                name: "VendorEmail",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "VendorName",
                table: "PurchaseOrders");

            migrationBuilder.AddColumn<int>(
                name: "VendorId",
                table: "Quotations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VendorId",
                table: "PurchaseOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "959bdb92-5c54-4e01-a241-70dff2949150", "AQAAAAIAAYagAAAAEBYFmTmUlhGsyPXifDBTGxVOJ1o9Th2hza22vWaCv1k1ESS9WXZJjZXMlVGPiRiMiQ==", "ecf07f41-8962-4252-8c96-26db9f5b84a5" });

            migrationBuilder.CreateIndex(
                name: "IX_Quotations_VendorId",
                table: "Quotations",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_VendorId",
                table: "PurchaseOrders",
                column: "VendorId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Venders_VendorId",
                table: "PurchaseOrders",
                column: "VendorId",
                principalTable: "Venders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Quotations_Venders_VendorId",
                table: "Quotations",
                column: "VendorId",
                principalTable: "Venders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Venders_VendorId",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Quotations_Venders_VendorId",
                table: "Quotations");

            migrationBuilder.DropIndex(
                name: "IX_Quotations_VendorId",
                table: "Quotations");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_VendorId",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "Quotations");

            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "PurchaseOrders");

            migrationBuilder.AddColumn<string>(
                name: "VendorEmail",
                table: "Quotations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VendorName",
                table: "Quotations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VendorEmail",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VendorName",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "bb2867f6-b6c1-4eca-be26-76366c169998", "AQAAAAIAAYagAAAAEJVK8up9ZB27YN5dY1f2QbzjQPWhlxGUh7Qnor/MA1zXQ+/P7iHIIUHRlKvcp1x0dA==", "a4c67702-6ebf-4953-ac7a-1bf27abbec97" });
        }
    }
}
