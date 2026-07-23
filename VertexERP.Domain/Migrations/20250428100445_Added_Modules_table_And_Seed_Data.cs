using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_Modules_table_And_Seed_Data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "e6c71a3b-c2e4-4a43-92bf-6073f60d205f", "AQAAAAIAAYagAAAAEKNoWzad4Vr6IBcKOJKK1w4dE3m+9YbPk0qlhkiCfEj6B4Oo4upJJ49lFQZBKH6Q5w==", new DateTimeOffset(new DateTime(2025, 4, 28, 10, 4, 43, 174, DateTimeKind.Unspecified).AddTicks(853), new TimeSpan(0, 0, 0, 0, 0)), "d6cbc844-b820-4eb0-b9a5-f3756541f483" });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Name", "IsActive", "CreatedBy", "CreatedOn" },
                values: new object[,]
                {
                     {1, "Core HR & Employee Management", true, "System", DateTimeOffset.Now},
                     {2, "WorkForce Time Management", true, "System", DateTimeOffset.Now},
                     {3, "Recruitment Management", true, "System", DateTimeOffset.Now},
                     {4, "Performance & Development", true, "System", DateTimeOffset.Now},
                     {5, "Asset & Logistics Management", true, "System", DateTimeOffset.Now},
                     {6, "Payroll Management", true, "System", DateTimeOffset.Now},
                     {7, "Dinner Management", true, "System", DateTimeOffset.Now},
                     {8, "Transportation Management", true, "System", DateTimeOffset.Now}
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "010e760a-94ea-41b5-a7f8-5861d96d9fbe", "AQAAAAIAAYagAAAAEJWxbYyH4l6qQi+LEbtGrWVxkqDQoE0JOLBZ9v1Q5AUm35s+4VllP8ye8MNYkHT4tw==", new DateTimeOffset(new DateTime(2025, 4, 24, 11, 31, 55, 849, DateTimeKind.Unspecified).AddTicks(8612), new TimeSpan(0, 0, 0, 0, 0)), "0da2fc30-bf47-424b-8b90-394e6abd398b" });
        }
    }
}
