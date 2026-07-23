using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class SeedDesignationandrole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Admin", "ADMIN" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "f0529d75-1b12-4673-86b2-2e11519d65fd", "AQAAAAIAAYagAAAAEJYbBNqJQwLRuP4evOW9FxRI1Rwkx4I4IK8xIiGMqkj6bEAJwhsHX1g2y5p9HLivAg==", new DateTimeOffset(new DateTime(2024, 11, 8, 14, 21, 28, 815, DateTimeKind.Unspecified).AddTicks(7150), new TimeSpan(0, 0, 0, 0, 0)), "e4f66bce-83bc-4635-b242-066a9d29cf74" });
         
            migrationBuilder.InsertData(
                table: "Designations",
                columns: new[] { "Type", "IsDeleted", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { "Intern", false, "System", DateTimeOffset.Now, null, null },
                    { "Trainee", false, "System", DateTimeOffset.Now, null, null },
                    { "Junior", false, "System", DateTimeOffset.Now, null, null },
                    { "Mid", false, "System", DateTimeOffset.Now, null, null },
                    { "Senior", false, "System", DateTimeOffset.Now, null, null },
                });

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "41d0f5ed-6270-41fb-90c5-cf5113f5d04f");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "1f731574-4d32-4f4a-9583-027efbe850ed", "AQAAAAIAAYagAAAAEBbiNpoIu/Ptj4RTyWunkucl19lW+RVpIUzNF/l50Cv+d9NvFh5b8RHQTojPm372aw==", new DateTimeOffset(new DateTime(2024, 11, 7, 9, 15, 44, 119, DateTimeKind.Unspecified).AddTicks(4484), new TimeSpan(0, 0, 0, 0, 0)), "574caa17-00ac-4fd3-9d20-b3058e979edb" });
        }
    }
}
