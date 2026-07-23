using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Add_UnitType_Asset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UnitType",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "be1fcad1-8fcf-48b9-aaac-bb8a3dcff0d4", "AQAAAAIAAYagAAAAEEaCBxkGNbPOy61f5QluB3m+Ur21xqXHI8EAjTBcohVzGOo7Ig6bJyvDwmHEfFtNkA==", "c23b0a1e-c607-412d-bbdb-7d99936ede0d" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnitType",
                table: "Assets");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f4c41c82-33df-48ca-9b03-6b53a0a9b3c2", "AQAAAAIAAYagAAAAEIY4jgnzknGbJXb992oYVMzm/ZfaYzyWhYa//XRPTF67qsRTP9ZFRw+ucyLUdQoOUA==", "d126b11b-21ab-422a-aebc-fc653205e526" });
        }
    }
}
