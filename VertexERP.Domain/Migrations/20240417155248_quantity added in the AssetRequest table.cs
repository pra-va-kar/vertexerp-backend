using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class quantityaddedintheAssetRequesttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Quantity",
                table: "AssetRequests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "94053922-f8b3-48d0-9f73-3f1e2ef9393e", "AQAAAAIAAYagAAAAELQULjpNcQIZ0ftjR19/UsAFIKqUpeRm9BTXGIPWjHdiuA4phToW9dcev89KaxPGpQ==", "b54a6cb1-654d-493d-882d-90132836370c" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "AssetRequests");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "be17a514-3d73-4f85-9f12-525c6936f62f", "AQAAAAIAAYagAAAAEGfvQ2xUjsiJNF/UUY9YtQYlhqVOfXYpgoxRWHhclJrZb1I0r1r9o5biVtLLDVcinQ==", "f00bacd0-7743-4464-a3a4-250f29d3964b" });
        }
    }
}
