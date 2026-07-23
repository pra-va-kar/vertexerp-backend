using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_Remarks_PurchaseOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Remarks",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "PurchaseOrders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "042a0fcb-1a06-43ec-89db-772e56f845d9", "AQAAAAIAAYagAAAAELy8/5Gl9JSUB2b18uMyoL2YEThniZ1OXMCY9/HoUXmXbJIWtxhFwL5Q6sGrD2Oc6g==", "c4aa0512-2e70-43d5-a261-0d07b9682f84" });
        }
    }
}
