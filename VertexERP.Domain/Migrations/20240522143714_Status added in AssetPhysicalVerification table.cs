using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class StatusaddedinAssetPhysicalVerificationtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "AssetPhysicalVerifications",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6cb1f7ef-91b1-4047-9a1a-2f1520627582", "AQAAAAIAAYagAAAAEDzlhK1/IstI6+8acgaEIJvVzC/rHAwx/CdEUu+FxKNn1HXzFIZmOWcsNVeLEP89uA==", "cbbfa038-f7b9-4f5c-8b78-8b1acdb0a1bd" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "AssetPhysicalVerifications");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "603b295a-f35d-461b-b982-ee143085c433", "AQAAAAIAAYagAAAAEAbyCdxcj/zUX9xS6O/JxAQD46O8+vTVkT4dFgGe7JUhsFQhP2IAAe9umqJTkVwC2A==", "2eb80b13-5ca8-4def-a5c9-0a14b8420d7f" });
        }
    }
}
