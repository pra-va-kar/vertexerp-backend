using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_FormSaveStatus_In_Review_And_ReviewLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FormSaveStatus",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FormSaveStatus",
                table: "ReviewLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "010e760a-94ea-41b5-a7f8-5861d96d9fbe", "AQAAAAIAAYagAAAAEJWxbYyH4l6qQi+LEbtGrWVxkqDQoE0JOLBZ9v1Q5AUm35s+4VllP8ye8MNYkHT4tw==", new DateTimeOffset(new DateTime(2025, 4, 24, 11, 31, 55, 849, DateTimeKind.Unspecified).AddTicks(8612), new TimeSpan(0, 0, 0, 0, 0)), "0da2fc30-bf47-424b-8b90-394e6abd398b" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FormSaveStatus",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "FormSaveStatus",
                table: "ReviewLogs");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "aa357f11-ad77-4371-bbba-110876842be3", "AQAAAAIAAYagAAAAEKD3ghsk4DnRI3JydDTPVkQ0CJ8ippbyo0nvgbA/EQ4fhLNhVb78EjhUlKAF5l2L4A==", new DateTimeOffset(new DateTime(2025, 4, 16, 9, 57, 34, 708, DateTimeKind.Unspecified).AddTicks(5071), new TimeSpan(0, 0, 0, 0, 0)), "324f54c0-57a3-4f20-9c10-c9db798d8662" });
        }
    }
}
