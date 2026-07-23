using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class added_InterviewEvaluations_InterviewEvaluationDetails_table_And_Added_InterviewerId_In_Vacanies_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InterviewerId",
                table: "Vacancies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "InterviewEvaluations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pros = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Cons = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VacancyId = table.Column<int>(type: "int", nullable: false),
                    InterviewerId = table.Column<int>(type: "int", nullable: false),
                    IntervieweeId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterviewEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterviewEvaluations_Employees_InterviewerId",
                        column: x => x.InterviewerId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InterviewEvaluations_Vacancies_VacancyId",
                        column: x => x.VacancyId,
                        principalTable: "Vacancies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InterviewEvaluations_VacancyReferalls_IntervieweeId",
                        column: x => x.IntervieweeId,
                        principalTable: "VacancyReferalls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InterviewEvaluationDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InterviewEvalutaionId = table.Column<int>(type: "int", nullable: false),
                    Criteria = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterviewEvaluationDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterviewEvaluationDetails_InterviewEvaluations_InterviewEvalutaionId",
                        column: x => x.InterviewEvalutaionId,
                        principalTable: "InterviewEvaluations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "30bc84ca-b1a4-46e5-be4e-f908198de1bc", "AQAAAAIAAYagAAAAEBWAAlLo5dsoHcjzj5mw7d7pMIN1EX4UD8lOn333tLqlPpZP92W7TESb/+COEbDLDw==", new DateTimeOffset(new DateTime(2025, 1, 27, 9, 48, 35, 349, DateTimeKind.Unspecified).AddTicks(9013), new TimeSpan(0, 0, 0, 0, 0)), "3653f651-73a4-4c65-8d31-8dd57fd79258" });

            migrationBuilder.CreateIndex(
                name: "IX_Vacancies_InterviewerId",
                table: "Vacancies",
                column: "InterviewerId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewEvaluationDetails_InterviewEvalutaionId",
                table: "InterviewEvaluationDetails",
                column: "InterviewEvalutaionId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewEvaluations_IntervieweeId",
                table: "InterviewEvaluations",
                column: "IntervieweeId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewEvaluations_InterviewerId",
                table: "InterviewEvaluations",
                column: "InterviewerId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewEvaluations_VacancyId",
                table: "InterviewEvaluations",
                column: "VacancyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vacancies_Employees_InterviewerId",
                table: "Vacancies",
                column: "InterviewerId",
                principalTable: "Employees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vacancies_Employees_InterviewerId",
                table: "Vacancies");

            migrationBuilder.DropTable(
                name: "InterviewEvaluationDetails");

            migrationBuilder.DropTable(
                name: "InterviewEvaluations");

            migrationBuilder.DropIndex(
                name: "IX_Vacancies_InterviewerId",
                table: "Vacancies");

            migrationBuilder.DropColumn(
                name: "InterviewerId",
                table: "Vacancies");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "ee62cb1e-47db-4cb1-b467-990f74acab0e", "AQAAAAIAAYagAAAAEPW5VsY1U2SQecNb+gAu3YnZWAR/dhR90u99MacP/P2UtjSzS9OanTLYQHmsFhJs6A==", new DateTimeOffset(new DateTime(2025, 1, 13, 14, 19, 24, 594, DateTimeKind.Unspecified).AddTicks(3080), new TimeSpan(0, 0, 0, 0, 0)), "9699be44-2be1-4753-ade9-e5c3802e0f0b" });
        }
    }
}
