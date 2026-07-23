using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class FullNamecolumnaddedinAspNetUserstable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "AspNetUsers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "FullName", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2043b5f0-ffac-421f-9564-1f049e00bcfb", null, "AQAAAAIAAYagAAAAEMiJuRLR1GTi4uSAJNh5Whz/CLV0qVHi2ZWNyC/Gqx3M3uumATF19EsIfWM86/9afg==", "6a05d381-42b6-4e2b-9ba7-6a0867d2a351" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e554ea8d-73aa-4edc-9a10-dddc01b7864f", "AQAAAAIAAYagAAAAEKJVyUc4kRFy67/cF/INAD6Z2Jwoj36mvy2LmZMxFR4jzl3xZO9QWZlyKKztUGyU0w==", "8f762d65-f35f-4bc9-afc4-ebde37dc5afb" });
        }
    }
}
