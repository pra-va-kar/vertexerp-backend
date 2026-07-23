using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class IsDeletedcolumnaddedinAssetRequesttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "AssetRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "460733cb-95d9-4ea7-b8bd-86339f8e1200", "AQAAAAIAAYagAAAAEJ5Jxn9tLi9JkDY56+xcJtWPcWPdWRd05veJsvmP5/rzMonIRVSiOCUKsdOWvhBlJg==", "809c7040-0554-4660-8efa-157c43b619e2" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "AssetRequests");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "94053922-f8b3-48d0-9f73-3f1e2ef9393e", "AQAAAAIAAYagAAAAELQULjpNcQIZ0ftjR19/UsAFIKqUpeRm9BTXGIPWjHdiuA4phToW9dcev89KaxPGpQ==", "b54a6cb1-654d-493d-882d-90132836370c" });
        }
    }
}
