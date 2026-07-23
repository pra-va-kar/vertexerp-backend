using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class VendorProposaltableadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VendorProposals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchaseRequestItemId = table.Column<int>(type: "int", nullable: false),
                    TaxPayerStatus = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Tax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VendorId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendorProposals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VendorProposals_PurchaseRequestItems_PurchaseRequestItemId",
                        column: x => x.PurchaseRequestItemId,
                        principalTable: "PurchaseRequestItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VendorProposals_Venders_VendorId",
                        column: x => x.VendorId,
                        principalTable: "Venders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "bb2867f6-b6c1-4eca-be26-76366c169998", "AQAAAAIAAYagAAAAEJVK8up9ZB27YN5dY1f2QbzjQPWhlxGUh7Qnor/MA1zXQ+/P7iHIIUHRlKvcp1x0dA==", "a4c67702-6ebf-4953-ac7a-1bf27abbec97" });

            migrationBuilder.CreateIndex(
                name: "IX_VendorProposals_PurchaseRequestItemId",
                table: "VendorProposals",
                column: "PurchaseRequestItemId");

            migrationBuilder.CreateIndex(
                name: "IX_VendorProposals_VendorId",
                table: "VendorProposals",
                column: "VendorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VendorProposals");

            
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6cb1f7ef-91b1-4047-9a1a-2f1520627582", "AQAAAAIAAYagAAAAEDzlhK1/IstI6+8acgaEIJvVzC/rHAwx/CdEUu+FxKNn1HXzFIZmOWcsNVeLEP89uA==", "cbbfa038-f7b9-4f5c-8b78-8b1acdb0a1bd" });
        }
    }
}
