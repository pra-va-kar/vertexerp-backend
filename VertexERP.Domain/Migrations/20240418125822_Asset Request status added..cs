using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class AssetRequeststatusadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "AssetRequests");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "AssetRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "da875b5f-1664-4757-b409-e433a08ee461", "AQAAAAIAAYagAAAAEFg+tgDWLXmql+1VdwGkgEFrc5yZwHvBYm21a2Kf7eCi8I4xwZCcwHIRxmVH9Eyd0w==", "a34252e6-eacc-4969-9152-9571e9ff2332" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "AssetRequests");

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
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
    }
}
