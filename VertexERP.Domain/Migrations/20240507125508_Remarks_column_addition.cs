using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Remarks_column_addition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "Quotations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "45786e2e-c903-4707-8a2c-b9d941cb0c9a", "AQAAAAIAAYagAAAAED0+kfFjVjHYDR/XYPhkhjO/+phYV7wYZvpNQT4fk+Yg1bzOeggYOqmsQ0WCydDDIQ==", "13ebc9fc-0336-4b0d-8ff3-967a4d9e0dcb" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "Quotations");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8c765265-ce46-42da-b2a9-fc5fec831a74", "AQAAAAIAAYagAAAAEF0aQpCi17o60JIRWRpW1O8XcJnV4xwR0SuT23zXBmgSfZ1j656H55M2eDXXeaiEBw==", "fc3d6adb-841b-436d-95be-601d73ce7402" });
        }
    }
}
