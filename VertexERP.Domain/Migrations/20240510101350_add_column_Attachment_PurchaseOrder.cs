using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class add_column_Attachment_PurchaseOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Attachment",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f9cd35d3-2541-4dfb-af65-3dccb4279796", "AQAAAAIAAYagAAAAEP36/2C/mgj/hFMD3lDCz7HBhFl2V5OJ0L7wmY6IQH4BN+iqlHpHHMmxgu7HOds0pQ==", "54ea72bc-ca1e-45c8-8891-d4072c98bd7c" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Attachment",
                table: "PurchaseOrders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "45786e2e-c903-4707-8a2c-b9d941cb0c9a", "AQAAAAIAAYagAAAAED0+kfFjVjHYDR/XYPhkhjO/+phYV7wYZvpNQT4fk+Yg1bzOeggYOqmsQ0WCydDDIQ==", "13ebc9fc-0336-4b0d-8ff3-967a4d9e0dcb" });
        }
    }
}
