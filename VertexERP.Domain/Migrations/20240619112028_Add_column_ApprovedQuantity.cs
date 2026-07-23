using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Add_column_ApprovedQuantity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "RequestedQuantity",
                table: "AssetRequests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a8606652-dbc3-4ec7-8f68-21953c1164e3", "AQAAAAIAAYagAAAAEGCa31Yjr8IC0D/AozYXss90rXZD7H6gXRhZ4UOb6YaotkZgT6+jI8y5DIVjhvRn8g==", "0cbe0f32-5d17-4437-8760-a8e9a6f757ed" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestedQuantity",
                table: "AssetRequests");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "04cd8e5e-1f69-4d33-a053-ee643f2d0612", "AQAAAAIAAYagAAAAENg8EgGj0QGcIbvzbIz8bd/Nb99Ua7QLt5FogZCkxPlWIQHfbSXsbHPs6TjLRI0ILg==", "01d3a3a4-8946-49e6-8ba6-39b26e97803b" });
        }
    }
}
