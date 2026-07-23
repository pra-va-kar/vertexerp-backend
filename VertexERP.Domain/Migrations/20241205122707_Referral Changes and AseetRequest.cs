using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class ReferralChangesandAseetRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "VacancyReferalls",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "0da965bf-b36b-457d-864d-d660fa6064b2", "AQAAAAIAAYagAAAAEAh4PryZf0W6nGl+Czh1xQVeWaeIB2QaqhdVk+2awQpkyFY4pXH8VH3Mu118bY5shQ==", new DateTimeOffset(new DateTime(2024, 12, 5, 12, 27, 6, 405, DateTimeKind.Unspecified).AddTicks(7860), new TimeSpan(0, 0, 0, 0, 0)), "df61459a-f13b-4a5f-9744-fdf1d4818de9" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "VacancyReferalls");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "ab94c8f5-cf43-473b-b514-c5565bac1d62", "AQAAAAIAAYagAAAAEM6rTD9DYsWTxTgRRo0aDJ3tfccltuvU163ypgG3BvzpQpHx+/azNI9qWFYZZ1lBIA==", new DateTimeOffset(new DateTime(2024, 12, 5, 12, 4, 56, 160, DateTimeKind.Unspecified).AddTicks(5141), new TimeSpan(0, 0, 0, 0, 0)), "7a00790c-d852-42d3-8911-1b231cae328d" });
        }
    }
}
