using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Added_Date_Column_VendorProposalApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "Date",
                table: "VendorProposalApprovals",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3cd3d2b9-b332-4ae4-8739-b3771c19e503", "AQAAAAIAAYagAAAAEC6vckOIC1R7b49010gOR1zhQnhBf0rvE2ECoVQMAwzeyPYLT/6zqpGYLv/N6ACwdw==", "949d4205-026f-4544-af37-61d4b2eb4e8f" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "VendorProposalApprovals");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3e884582-019b-4a17-a283-4d20db7f9fd0", "AQAAAAIAAYagAAAAEPUQwkWP2HIG5H6U+uHur5RY3vB3YOVT3cpgrS8MHxqj+wn6gNWK7A+xT7G/APDREQ==", "8bade4c6-20d5-4dbd-812c-60f51adc458a" });
        }
    }
}
