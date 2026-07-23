using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Add_AlternatePhoneNumber_Column_Asset_Vendor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AlternateContactNumber",
                table: "Venders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AlternateContactNumber",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7145daa3-9fa3-4e30-a419-8fb0c4cec088", "AQAAAAIAAYagAAAAEGvG8l3cTtl9OHfQ2hl6/PwlM1IOMZc5eZlsfZruDycs0u2dfCGVmjzW9zaBke7uLg==", "b5bc643f-b831-447f-9f7b-152caabdacc3" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlternateContactNumber",
                table: "Venders");

            migrationBuilder.DropColumn(
                name: "AlternateContactNumber",
                table: "Assets");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c85cfe36-81f5-4c6e-b363-5f06f448ff10", "AQAAAAIAAYagAAAAENQJxadqeWkU58iPXFYhFjd6Ue4zigS0gOlwy+2tfHFR/LybSqMQdHzfYLnexQrY3A==", "d4ed13ad-d49f-4ab3-8b76-da5f2564b357" });
        }
    }
}
