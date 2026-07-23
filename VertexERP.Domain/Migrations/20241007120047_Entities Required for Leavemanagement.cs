using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class EntitiesRequiredforLeavemanagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FiscalYear",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FiscalYear", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeaveTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeaveConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FiscalYearId = table.Column<int>(type: "int", nullable: false),
                    LeaveTypeId = table.Column<int>(type: "int", nullable: false),
                    DaysAllocated = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveConfigurations_FiscalYear_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYear",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LeaveConfigurations_LeaveTypes_LeaveTypeId",
                        column: x => x.LeaveTypeId,
                        principalTable: "LeaveTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "5123a4b1-2bfc-4c20-a168-952e56e22a18", "AQAAAAIAAYagAAAAEJn551Ux73RaA2e9wRTcHkDkZIx94Fbb8pup5TtSyPXYBaXZscvq9H0RpdyMnZAb3g==", new DateTimeOffset(new DateTime(2024, 10, 7, 12, 0, 46, 698, DateTimeKind.Unspecified).AddTicks(4870), new TimeSpan(0, 0, 0, 0, 0)), "cf458789-5f4a-4957-bc37-a59a120263ca" });

            migrationBuilder.CreateIndex(
                name: "IX_LeaveConfigurations_FiscalYearId",
                table: "LeaveConfigurations",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveConfigurations_LeaveTypeId",
                table: "LeaveConfigurations",
                column: "LeaveTypeId");

            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [dbo].[LeaveTypes] ON;

                INSERT [dbo].[LeaveTypes] ([Id], [Name]) VALUES (1, N'Annual Leave');
                INSERT [dbo].[LeaveTypes] ([Id], [Name]) VALUES (2, N'Sick Leave');
                INSERT [dbo].[LeaveTypes] ([Id], [Name]) VALUES (3, N'Casual Leave');
                INSERT [dbo].[LeaveTypes] ([Id], [Name]) VALUES (4, N'Grievance Leave');
                INSERT [dbo].[LeaveTypes] ([Id], [Name]) VALUES (5, N'Maternity Leave');

                SET IDENTITY_INSERT [dbo].[LeaveTypes] OFF;
            ");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveConfigurations");

            migrationBuilder.DropTable(
                name: "FiscalYear");

            migrationBuilder.DropTable(
                name: "LeaveTypes");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "bc06d960-e1c9-45b8-a587-98943f394273", "AQAAAAIAAYagAAAAECcU06GLUz68llqIadZz/1iFmDhKPU7YTMSL1fHVX5ZSqEXO7fFJtWkrqfLIY2tefQ==", new DateTimeOffset(new DateTime(2024, 10, 1, 12, 22, 26, 99, DateTimeKind.Unspecified).AddTicks(7987), new TimeSpan(0, 0, 0, 0, 0)), "f9577f02-8754-4e55-b42d-19e185676eac" });
        }
    }
}
