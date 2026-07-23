using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class VacancyReferallTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VacancyReferalls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    AttachmentUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferredBy = table.Column<int>(type: "int", nullable: false),
                    VacancyId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VacancyReferalls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VacancyReferalls_Employees_ReferredBy",
                        column: x => x.ReferredBy,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VacancyReferalls_Vacancies_VacancyId",
                        column: x => x.VacancyId,
                        principalTable: "Vacancies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "7d535190-0652-497f-b67b-2f07e990dfcc", "AQAAAAIAAYagAAAAEIVHbavsThFMRfNbpPQAqLUBBGG3mdLq/WWaXAxqiIoXseDvGOS84rrAR03+fJ9a3w==", new DateTimeOffset(new DateTime(2024, 11, 15, 16, 5, 58, 577, DateTimeKind.Unspecified).AddTicks(7968), new TimeSpan(0, 0, 0, 0, 0)), "9b0e180c-4d73-4328-a12d-92ebd7347471" });

            migrationBuilder.CreateIndex(
                name: "IX_VacancyReferalls_ReferredBy",
                table: "VacancyReferalls",
                column: "ReferredBy");

            migrationBuilder.CreateIndex(
                name: "IX_VacancyReferalls_VacancyId",
                table: "VacancyReferalls",
                column: "VacancyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VacancyReferalls");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "f0529d75-1b12-4673-86b2-2e11519d65fd", "AQAAAAIAAYagAAAAEJYbBNqJQwLRuP4evOW9FxRI1Rwkx4I4IK8xIiGMqkj6bEAJwhsHX1g2y5p9HLivAg==", new DateTimeOffset(new DateTime(2024, 11, 8, 14, 21, 28, 815, DateTimeKind.Unspecified).AddTicks(7150), new TimeSpan(0, 0, 0, 0, 0)), "e4f66bce-83bc-4635-b242-066a9d29cf74" });
        }
    }
}
