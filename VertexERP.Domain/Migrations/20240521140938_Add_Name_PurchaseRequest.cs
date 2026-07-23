using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Add_Name_PurchaseRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "PurchaseRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "603b295a-f35d-461b-b982-ee143085c433", "AQAAAAIAAYagAAAAEAbyCdxcj/zUX9xS6O/JxAQD46O8+vTVkT4dFgGe7JUhsFQhP2IAAe9umqJTkVwC2A==", "2eb80b13-5ca8-4def-a5c9-0a14b8420d7f" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "PurchaseRequests");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6a9fab86-720d-4492-87cb-4929499ba588", "AQAAAAIAAYagAAAAEN6Ef/2B/tPO4S5vk2fOTRsZvPpApzYjEvWTuIcc17PKUiDdz3mIQi/VvL10Cu1F0Q==", "17ef6abe-4474-43f8-9b92-1a1dfa5742f0" });
        }
    }
}
