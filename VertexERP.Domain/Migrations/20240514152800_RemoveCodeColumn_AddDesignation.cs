using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCodeColumn_AddDesignation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "Venders");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Assets");

            migrationBuilder.AddColumn<string>(
                name: "Designation",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerId",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "Designation", "ManagerId", "PasswordHash", "SecurityStamp" },
                values: new object[] { "dcfb1171-9efa-4e06-8ad8-4e8cce961ad7", null, null, "AQAAAAIAAYagAAAAEBaYyTEIq4NBr7KRJf/7An1F3Jt1HWmd9NaS/TVrH65n7FrwomsO/yWZXCSvOwpZ6A==", "7d0c1755-ca05-4239-bfee-fdd4fcd46503" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Designation",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ManagerId",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Venders",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "PurchaseRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Assets",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");
           
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2d240db4-2983-42d2-b882-1950bd226935", "AQAAAAIAAYagAAAAEGRf5e4Tijzv+tyly/q0RSAEr+xx246a35JhxTGJ6jLQYlwjK+ycH4GGspiyxy1oAg==", "8be214ee-495c-4fbe-8730-ac7b055e7637" });
        }
    }
}
