using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_MeetingDate_Column_In_Reviews_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "MeetingDate",
                table: "Reviews",
                type: "date",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "ae842ba3-3780-41e9-a051-70d2fbee18de", "AQAAAAIAAYagAAAAEBWdSRl+Uh59rYH4sp97B/1ga7tar46DWprKR6FgotY+h25bqj59REjX/yss+KCxPg==", new DateTimeOffset(new DateTime(2025, 2, 27, 12, 12, 20, 97, DateTimeKind.Unspecified).AddTicks(3972), new TimeSpan(0, 0, 0, 0, 0)), "bb98c516-a9e5-44dd-a56e-4418555d27ea" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MeetingDate",
                table: "Reviews");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "d5fdc528-16d5-45ce-ac83-e9a2dd41dc82", "AQAAAAIAAYagAAAAELxBgiQuFUw2YmRClbVIou3rSx/LMLVxKvd/js5i1AWj4OxnR08qJtLLCYWKXyXFqA==", new DateTimeOffset(new DateTime(2025, 2, 13, 11, 29, 44, 919, DateTimeKind.Unspecified).AddTicks(5630), new TimeSpan(0, 0, 0, 0, 0)), "69537466-2a96-42da-86db-fd225bbd1a5d" });
        }
    }
}
