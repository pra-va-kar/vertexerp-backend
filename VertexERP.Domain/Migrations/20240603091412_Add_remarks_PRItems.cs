using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Add_remarks_PRItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "PurchaseRequestItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f4c41c82-33df-48ca-9b03-6b53a0a9b3c2", "AQAAAAIAAYagAAAAEIY4jgnzknGbJXb992oYVMzm/ZfaYzyWhYa//XRPTF67qsRTP9ZFRw+ucyLUdQoOUA==", "d126b11b-21ab-422a-aebc-fc653205e526" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "PurchaseRequestItems");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d91e44fd-410c-4eb7-8bd9-c0cf6cd08377", "AQAAAAIAAYagAAAAEJscsQZfJ8ioAthgDqz86Hmc0SIl8mHEY4YDubE4Q29BIflx4g6CAQsd63czD4HYQQ==", "cc552630-b186-44b5-a3a4-200f72f9cb68" });
        }
    }
}
