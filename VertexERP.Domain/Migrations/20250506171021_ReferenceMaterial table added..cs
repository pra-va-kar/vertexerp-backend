using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class ReferenceMaterialtableadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReferenceMaterials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferenceMaterials_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReferenceMaterialCompletionTrackings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    ReferenceMaterialId = table.Column<int>(type: "int", nullable: false),
                    CompletionStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceMaterialCompletionTrackings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferenceMaterialCompletionTrackings_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReferenceMaterialCompletionTrackings_ReferenceMaterials_ReferenceMaterialId",
                        column: x => x.ReferenceMaterialId,
                        principalTable: "ReferenceMaterials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "13b5a2c9-ecfb-4649-9abf-4a5d54331db3", "AQAAAAIAAYagAAAAEMwXDEEzCi+xmq35lLHTzEFMzz/R443/VPYgK9+k7aGEy2sdzm7GDnXkFUVGKOxljw==", new DateTimeOffset(new DateTime(2025, 5, 6, 17, 10, 19, 305, DateTimeKind.Unspecified).AddTicks(3772), new TimeSpan(0, 0, 0, 0, 0)), "0e16f7a5-9e46-4935-b6be-c356c787584d" });

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceMaterialCompletionTrackings_EmployeeId",
                table: "ReferenceMaterialCompletionTrackings",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceMaterialCompletionTrackings_ReferenceMaterialId",
                table: "ReferenceMaterialCompletionTrackings",
                column: "ReferenceMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceMaterials_DepartmentId",
                table: "ReferenceMaterials",
                column: "DepartmentId");
            migrationBuilder.InsertData(
            table: "AspNetRoleClaims",
            columns: new[] { "RoleId", "ClaimType", "ClaimValue", "ModuleId" },
            values: new object[,]
            {
                // fOR SUPER ADMIN
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ReferenceMaterial.Create",1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ReferenceMaterial.Update", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ReferenceMaterial.View", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ReferenceMaterial.Delete", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ExitForm.Create", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ExitForm.Update", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ExitForm.View", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ExitForm.Delete", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ResignationDetails.Create", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ResignationDetails.Update", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ResignationDetails.View", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ResignationDetails.Delete", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Create", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Update", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ReferenceMaterialCompletionTracking.View", 1},
                     {"341743f0-asd2-42de-afbf-59kmkkmk72cf6", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Delete", 1},

                     // For admin
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ReferenceMaterial.Create",1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ReferenceMaterial.Update", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ReferenceMaterial.View", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ReferenceMaterial.Delete", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ExitForm.Create", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ExitForm.Update", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ExitForm.View", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ExitForm.Delete", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ResignationDetails.Create", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ResignationDetails.Update", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ResignationDetails.View", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ResignationDetails.Delete", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Create", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Update", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ReferenceMaterialCompletionTracking.View", 1},
                     {"41d0f5ed-6270-41fb-90c5-cf5113f5d04f", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Delete", 1},
                     //Hr
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ReferenceMaterial.Create",1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ReferenceMaterial.Update", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ReferenceMaterial.View", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ReferenceMaterial.Delete", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ExitForm.Create", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ExitForm.Update", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ExitForm.View", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ExitForm.Delete", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ResignationDetails.Create", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ResignationDetails.Update", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ResignationDetails.View", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ResignationDetails.Delete", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Create", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Update", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ReferenceMaterialCompletionTracking.View", 1},
                     {"12345678-abcd-4321-efgh-5678ijklmnop", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Delete", 1},
                     // For manager
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ReferenceMaterial.Create",1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ReferenceMaterial.Update", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ReferenceMaterial.View", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ReferenceMaterial.Delete", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ExitForm.Create", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ExitForm.Update", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ExitForm.View", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ExitForm.Delete", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ResignationDetails.Create", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ResignationDetails.Update", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ResignationDetails.View", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ResignationDetails.Delete", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Create", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Update", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ReferenceMaterialCompletionTracking.View", 1},
                     {"271eae04-f893-4d60-b181-6e5bb60cc084", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Delete", 1},

                     //For Employee
                     {"f91429b7-9a71-4114-b582-e3cb133a16b9", "Permission", "Permissions.ReferenceMaterial.View", 1},
                     {"f91429b7-9a71-4114-b582-e3cb133a16b9", "Permission", "Permissions.ExitForm.View", 1},
                     {"f91429b7-9a71-4114-b582-e3cb133a16b9", "Permission", "Permissions.ResignationDetails.Create", 1},
                     {"f91429b7-9a71-4114-b582-e3cb133a16b9", "Permission", "Permissions.ResignationDetails.Update", 1},
                     {"f91429b7-9a71-4114-b582-e3cb133a16b9", "Permission", "Permissions.ResignationDetails.View", 1},
                     {"f91429b7-9a71-4114-b582-e3cb133a16b9", "Permission", "Permissions.ReferenceMaterialCompletionTracking.Create", 1},
                     {"f91429b7-9a71-4114-b582-e3cb133a16b9", "Permission", "Permissions.ReferenceMaterialCompletionTracking.View", 1}


            });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReferenceMaterialCompletionTrackings");

            migrationBuilder.DropTable(
                name: "ReferenceMaterials");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "287f3f7f-969e-47a3-9344-fa6fd7c74783", "AQAAAAIAAYagAAAAEIiNCxTZ2iQ1yvBO4/VjkOkQIjZYH3gfel6rY2NDMSV7f5cWPOAE119gA8G/jrs7GQ==", new DateTimeOffset(new DateTime(2025, 5, 6, 10, 19, 37, 345, DateTimeKind.Unspecified).AddTicks(3912), new TimeSpan(0, 0, 0, 0, 0)), "00f42bca-f82a-45a2-94e5-8d3ce7c75ea3" });
        }
    }
}
