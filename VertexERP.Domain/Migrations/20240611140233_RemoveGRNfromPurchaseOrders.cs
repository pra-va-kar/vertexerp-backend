using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class RemoveGRNfromPurchaseOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoodRecieveNote",
                table: "PurchaseOrders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "04cd8e5e-1f69-4d33-a053-ee643f2d0612", "AQAAAAIAAYagAAAAENg8EgGj0QGcIbvzbIz8bd/Nb99Ua7QLt5FogZCkxPlWIQHfbSXsbHPs6TjLRI0ILg==", "01d3a3a4-8946-49e6-8ba6-39b26e97803b" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GoodRecieveNote",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3a32a7a2-55f9-48ea-9245-d5ecc2a5b879", "AQAAAAIAAYagAAAAEPmxkAQuTH7Vl3dJtVDQn1g0Dfp5zw4X1N42trTt3qEmo2fog0lKJTYuW++oU3+INw==", "fa64f37f-e2ea-469e-9ede-2601315408d6" });
        }
    }
}
