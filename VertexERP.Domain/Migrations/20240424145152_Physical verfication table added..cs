using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Physicalverficationtableadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetPhysicalVerifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetRequestId = table.Column<int>(type: "int", nullable: false),
                    VerifiedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetPhysicalVerifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetPhysicalVerifications_AssetRequests_AssetRequestId",
                        column: x => x.AssetRequestId,
                        principalTable: "AssetRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7fe1150c-767a-4133-84fc-86626d79384d", "AQAAAAIAAYagAAAAELZhJCs0eVnFvCJIkyP21hu3RU2cGOjk+gIV1sQNKG1kUCsZUUaln/66xLN9vuwCkg==", "960c3c15-c6ee-44d5-8e3b-b88e1a3a1dc2" });

            migrationBuilder.CreateIndex(
                name: "IX_AssetPhysicalVerifications_AssetRequestId",
                table: "AssetPhysicalVerifications",
                column: "AssetRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetPhysicalVerifications");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "da875b5f-1664-4757-b409-e433a08ee461", "AQAAAAIAAYagAAAAEFg+tgDWLXmql+1VdwGkgEFrc5yZwHvBYm21a2Kf7eCi8I4xwZCcwHIRxmVH9Eyd0w==", "a34252e6-eacc-4969-9152-9571e9ff2332" });
        }
    }
}
