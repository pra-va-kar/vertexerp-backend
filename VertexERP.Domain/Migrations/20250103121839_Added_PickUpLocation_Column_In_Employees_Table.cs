using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_PickUpLocation_Column_In_Employees_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PickUpLocation",
                table: "Employees",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "dae37d6a-7871-4d3e-af66-d54f1716adb4", "AQAAAAIAAYagAAAAEBzDot2OmmieMmwEFxt8ThVgZ2dr1FP2tfIGHxSuyb50OqQEbJF+nCnnPmvzRj7Qvw==", new DateTimeOffset(new DateTime(2025, 1, 3, 12, 18, 38, 92, DateTimeKind.Unspecified).AddTicks(3371), new TimeSpan(0, 0, 0, 0, 0)), "15cf8991-51a7-4940-a849-72213a4e98fa" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PickUpLocation",
                table: "Employees");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "e5721ac6-3e2d-4f3e-b58c-1b4d522da119", "AQAAAAIAAYagAAAAEKlFcFRcBERT30EZSzgmjlx/8zM5DkHr1syOU8ryixx37BTmQbTbw+51UkaQ2gwxwg==", new DateTimeOffset(new DateTime(2025, 1, 3, 10, 19, 20, 514, DateTimeKind.Unspecified).AddTicks(9627), new TimeSpan(0, 0, 0, 0, 0)), "ae78c708-76b1-4abc-9c12-120cdae3d784" });
        }
    }
}
