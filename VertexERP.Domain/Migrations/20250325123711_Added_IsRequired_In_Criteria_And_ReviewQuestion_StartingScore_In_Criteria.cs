using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_IsRequired_In_Criteria_And_ReviewQuestion_StartingScore_In_Criteria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Score",
                table: "Criteria",
                newName: "StartingScore");

            migrationBuilder.AddColumn<bool>(
                name: "IsRequired",
                table: "ReviewQuestions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "EndingScore",
                table: "Criteria",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsRequired",
                table: "Criteria",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "3f0f96f2-8d10-4cd3-941b-9ce29dc2324d", "AQAAAAIAAYagAAAAEHqVYPenbx5zMK3xaKlxn+DZ8vLGIeE1VGBngaq2ODhqgQ4nVPadHhKnYFNp517Tkg==", new DateTimeOffset(new DateTime(2025, 3, 25, 12, 37, 9, 719, DateTimeKind.Unspecified).AddTicks(3696), new TimeSpan(0, 0, 0, 0, 0)), "fb0122ba-fd11-47a4-8d11-e1952c270438" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRequired",
                table: "ReviewQuestions");

            migrationBuilder.DropColumn(
                name: "EndingScore",
                table: "Criteria");

            migrationBuilder.DropColumn(
                name: "IsRequired",
                table: "Criteria");

            migrationBuilder.RenameColumn(
                name: "StartingScore",
                table: "Criteria",
                newName: "Score");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "e68003c9-5966-40e4-ad0b-7193d24c2843", "AQAAAAIAAYagAAAAECDctmB+qxv7UAU+44Mjh1tVgCI9NeAiLC1YIq/2Q5tKHzDg1I1FkWqhSBOYZXnYXg==", new DateTimeOffset(new DateTime(2025, 3, 20, 10, 0, 2, 595, DateTimeKind.Unspecified).AddTicks(6541), new TimeSpan(0, 0, 0, 0, 0)), "ed57d032-2259-44f1-92fe-b58703491ebc" });
        }
    }
}
