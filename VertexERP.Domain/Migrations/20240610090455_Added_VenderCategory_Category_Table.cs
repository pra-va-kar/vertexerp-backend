using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_VenderCategory_Category_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VenderCategory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenderId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenderCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VenderCategory_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VenderCategory_Venders_VenderId",
                        column: x => x.VenderId,
                        principalTable: "Venders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "042a0fcb-1a06-43ec-89db-772e56f845d9", "AQAAAAIAAYagAAAAELy8/5Gl9JSUB2b18uMyoL2YEThniZ1OXMCY9/HoUXmXbJIWtxhFwL5Q6sGrD2Oc6g==", "c4aa0512-2e70-43d5-a261-0d07b9682f84" });

            migrationBuilder.CreateIndex(
                name: "IX_VenderCategory_CategoryId",
                table: "VenderCategory",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_VenderCategory_VenderId",
                table: "VenderCategory",
                column: "VenderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VenderCategory");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "be1fcad1-8fcf-48b9-aaac-bb8a3dcff0d4", "AQAAAAIAAYagAAAAEEaCBxkGNbPOy61f5QluB3m+Ur21xqXHI8EAjTBcohVzGOo7Ig6bJyvDwmHEfFtNkA==", "c23b0a1e-c607-412d-bbdb-7d99936ede0d" });
        }
    }
}
