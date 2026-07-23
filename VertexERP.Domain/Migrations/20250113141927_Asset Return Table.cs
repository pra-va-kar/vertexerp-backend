using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class AssetReturnTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetReturns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AssetRequestId = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedBy = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetReturns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetReturns_AspNetUsers_ApprovedBy",
                        column: x => x.ApprovedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetReturns_AssetRequests_AssetRequestId",
                        column: x => x.AssetRequestId,
                        principalTable: "AssetRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "ee62cb1e-47db-4cb1-b467-990f74acab0e", "AQAAAAIAAYagAAAAEPW5VsY1U2SQecNb+gAu3YnZWAR/dhR90u99MacP/P2UtjSzS9OanTLYQHmsFhJs6A==", new DateTimeOffset(new DateTime(2025, 1, 13, 14, 19, 24, 594, DateTimeKind.Unspecified).AddTicks(3080), new TimeSpan(0, 0, 0, 0, 0)), "9699be44-2be1-4753-ade9-e5c3802e0f0b" });

            migrationBuilder.CreateIndex(
                name: "IX_AssetReturns_ApprovedBy",
                table: "AssetReturns",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AssetReturns_AssetRequestId",
                table: "AssetReturns",
                column: "AssetRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetReturns");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "db34ac2a-0873-4295-b65b-7b1affa2c7d9", "AQAAAAIAAYagAAAAEJE6lSEMMUSjj2W/ew4Ono8ebKeYIud5tAC6e7OT5rqCrof4IhhNluST/xyWXa/Zmw==", new DateTimeOffset(new DateTime(2025, 1, 6, 12, 7, 10, 156, DateTimeKind.Unspecified).AddTicks(4995), new TimeSpan(0, 0, 0, 0, 0)), "23aefc48-3c9b-4a0a-b1bd-5c6a38a8d01f" });
        }
    }
}
