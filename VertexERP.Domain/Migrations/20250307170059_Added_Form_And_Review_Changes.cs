using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_Form_And_Review_Changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FormId",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompetencyId",
                table: "ReviewQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "ReviewQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Interval",
                table: "Criteria",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "Criteria",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FormId",
                table: "Competency",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Forms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Forms", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "fc71cec2-6681-40b8-933f-d94bf2c07c05", "AQAAAAIAAYagAAAAEE29BXP5/BtjU4lp5PElX6W+owBA+XtphsGH9oYf6ip6RCc0PQsPRZKjHpPqB3b5Mw==", new DateTimeOffset(new DateTime(2025, 3, 7, 17, 0, 57, 861, DateTimeKind.Unspecified).AddTicks(5711), new TimeSpan(0, 0, 0, 0, 0)), "2acce2d4-5074-4c4e-926f-69ae33b2af88" });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_FormId",
                table: "Reviews",
                column: "FormId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewQuestions_CompetencyId",
                table: "ReviewQuestions",
                column: "CompetencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Competency_FormId",
                table: "Competency",
                column: "FormId");

            migrationBuilder.AddForeignKey(
                name: "FK_Competency_Forms_FormId",
                table: "Competency",
                column: "FormId",
                principalTable: "Forms",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewQuestions_Competency_CompetencyId",
                table: "ReviewQuestions",
                column: "CompetencyId",
                principalTable: "Competency",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Forms_FormId",
                table: "Reviews",
                column: "FormId",
                principalTable: "Forms",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Competency_Forms_FormId",
                table: "Competency");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewQuestions_Competency_CompetencyId",
                table: "ReviewQuestions");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Forms_FormId",
                table: "Reviews");

            migrationBuilder.DropTable(
                name: "Forms");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_FormId",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_ReviewQuestions_CompetencyId",
                table: "ReviewQuestions");

            migrationBuilder.DropIndex(
                name: "IX_Competency_FormId",
                table: "Competency");

            migrationBuilder.DropColumn(
                name: "FormId",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "CompetencyId",
                table: "ReviewQuestions");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "ReviewQuestions");

            migrationBuilder.DropColumn(
                name: "Interval",
                table: "Criteria");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "Criteria");

            migrationBuilder.DropColumn(
                name: "FormId",
                table: "Competency");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "ae842ba3-3780-41e9-a051-70d2fbee18de", "AQAAAAIAAYagAAAAEBWdSRl+Uh59rYH4sp97B/1ga7tar46DWprKR6FgotY+h25bqj59REjX/yss+KCxPg==", new DateTimeOffset(new DateTime(2025, 2, 27, 12, 12, 20, 97, DateTimeKind.Unspecified).AddTicks(3972), new TimeSpan(0, 0, 0, 0, 0)), "bb98c516-a9e5-44dd-a56e-4418555d27ea" });
        }
    }
}
