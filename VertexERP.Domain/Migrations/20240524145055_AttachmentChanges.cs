using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class AttachmentChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "EstimatedUnitCost",
                table: "PurchaseRequestItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "807266cb-a975-4c1a-adcd-88de3e524007", "AQAAAAIAAYagAAAAENVe9sh7tlxN8Gk+I8CckxedCBk08MT15Hdv5t1L3mvPmjRwkoBoMuJSJkQh3dXGsQ==", "2df04f65-1c26-4e17-aca1-5b8616d4a281" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstimatedUnitCost",
                table: "PurchaseRequestItems");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "959bdb92-5c54-4e01-a241-70dff2949150", "AQAAAAIAAYagAAAAEBYFmTmUlhGsyPXifDBTGxVOJ1o9Th2hza22vWaCv1k1ESS9WXZJjZXMlVGPiRiMiQ==", "ecf07f41-8962-4252-8c96-26db9f5b84a5" });
        }
    }
}
