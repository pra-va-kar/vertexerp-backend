using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class EntitesforPunchInOut : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Attendance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PunchInTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    PunchInRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PunchOutTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    PunchOutRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attendance_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "7a10337b-aa4b-4a5c-ad80-0f0f965647b4", "AQAAAAIAAYagAAAAEKfgRpicDNA29onK+sY3wmfHul5GMIqwFtZGJASyl5nyURvHstSHkQjiPbDuT6iKow==", new DateTimeOffset(new DateTime(2024, 10, 7, 16, 14, 47, 896, DateTimeKind.Unspecified).AddTicks(8090), new TimeSpan(0, 0, 0, 0, 0)), "5ffabae7-328e-4b72-a49f-7e9ffb14f640" });

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_EmployeeId",
                table: "Attendance",
                column: "EmployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendance");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "5123a4b1-2bfc-4c20-a168-952e56e22a18", "AQAAAAIAAYagAAAAEJn551Ux73RaA2e9wRTcHkDkZIx94Fbb8pup5TtSyPXYBaXZscvq9H0RpdyMnZAb3g==", new DateTimeOffset(new DateTime(2024, 10, 7, 12, 0, 46, 698, DateTimeKind.Unspecified).AddTicks(4870), new TimeSpan(0, 0, 0, 0, 0)), "cf458789-5f4a-4957-bc37-a59a120263ca" });
        }
    }
}
