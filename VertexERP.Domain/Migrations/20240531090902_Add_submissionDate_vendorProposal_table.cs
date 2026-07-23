using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class Add_submissionDate_vendorProposal_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "DateOfSubmission",
                table: "VendorProposals",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d91e44fd-410c-4eb7-8bd9-c0cf6cd08377", "AQAAAAIAAYagAAAAEJscsQZfJ8ioAthgDqz86Hmc0SIl8mHEY4YDubE4Q29BIflx4g6CAQsd63czD4HYQQ==", "cc552630-b186-44b5-a3a4-200f72f9cb68" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfSubmission",
                table: "VendorProposals");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3cd3d2b9-b332-4ae4-8739-b3771c19e503", "AQAAAAIAAYagAAAAEC6vckOIC1R7b49010gOR1zhQnhBf0rvE2ECoVQMAwzeyPYLT/6zqpGYLv/N6ACwdw==", "949d4205-026f-4544-af37-61d4b2eb4e8f" });
        }
    }
}
