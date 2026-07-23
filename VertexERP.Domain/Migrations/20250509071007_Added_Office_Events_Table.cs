using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_Office_Events_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OfficeEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfficeEvents", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "a5a89ed4-b505-4317-a00f-a3c7fc1e628f", "AQAAAAIAAYagAAAAEKsbmQGom4IKdoyRJszCdp5CWK34z9EZO5z1rFuiVw8jJV5HgNI+eMbZOYYNYAR4Ew==", new DateTimeOffset(new DateTime(2025, 5, 9, 7, 10, 3, 830, DateTimeKind.Unspecified).AddTicks(2718), new TimeSpan(0, 0, 0, 0, 0)), "89251afa-7bf4-42be-9bca-e7799746b156" });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "RoleId", "ClaimType", "ClaimValue", "ModuleId" },
                values: new object[,]
                {
                     //Super Admin
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.OfficeEvent.Create",2},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.OfficeEvent.Update", 2},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.OfficeEvent.View", 2},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.OfficeEvent.Delete", 2},
                     
                     //Admin
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.OfficeEvent.Create",2},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.OfficeEvent.Update", 2},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.OfficeEvent.View", 2},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.OfficeEvent.Delete", 2},
                     
                     //Hr
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.OfficeEvent.Create",2},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.OfficeEvent.Update", 2},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.OfficeEvent.View", 2},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.OfficeEvent.Delete", 2},
           });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OfficeEvents");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "33e84913-149c-4140-a5ec-58c95d5c613f", "AQAAAAIAAYagAAAAEJbxuyYJJ2O2DKR9XRCY9wCM6Cnj+mz9KG8KYSgFI4Cg0MICt4amb+UDFXvwXUm0eg==", new DateTimeOffset(new DateTime(2025, 5, 7, 15, 5, 32, 494, DateTimeKind.Unspecified).AddTicks(6266), new TimeSpan(0, 0, 0, 0, 0)), "352c5797-4fbe-4549-b493-f5949b0df581" });
        }
    }
}
