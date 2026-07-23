using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Add_VendorProposalApproval_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VendorProposalApprovals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Approver = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PurchaseRequestId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendorProposalApprovals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VendorProposalApprovals_PurchaseRequests_PurchaseRequestId",
                        column: x => x.PurchaseRequestId,
                        principalTable: "PurchaseRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3e884582-019b-4a17-a283-4d20db7f9fd0", "AQAAAAIAAYagAAAAEPUQwkWP2HIG5H6U+uHur5RY3vB3YOVT3cpgrS8MHxqj+wn6gNWK7A+xT7G/APDREQ==", "8bade4c6-20d5-4dbd-812c-60f51adc458a" });

            migrationBuilder.CreateIndex(
                name: "IX_VendorProposalApprovals_PurchaseRequestId",
                table: "VendorProposalApprovals",
                column: "PurchaseRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VendorProposalApprovals");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "807266cb-a975-4c1a-adcd-88de3e524007", "AQAAAAIAAYagAAAAENVe9sh7tlxN8Gk+I8CckxedCBk08MT15Hdv5t1L3mvPmjRwkoBoMuJSJkQh3dXGsQ==", "2df04f65-1c26-4e17-aca1-5b8616d4a281" });
        }
    }
}
