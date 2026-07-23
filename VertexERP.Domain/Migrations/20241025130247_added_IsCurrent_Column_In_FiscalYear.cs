using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class added_IsCurrent_Column_In_FiscalYear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCurrent",
                table: "FiscalYear",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "1f3b1216-2e31-4e89-b3cd-772c9429540b", "AQAAAAIAAYagAAAAEPi5bzW+P0/yp820ubMs07jpCzMSEAWzVCtt6xQmnI2zpmzmQCUdpPzYmCS2Sz8ZqQ==", new DateTimeOffset(new DateTime(2024, 10, 25, 13, 2, 44, 809, DateTimeKind.Unspecified).AddTicks(4555), new TimeSpan(0, 0, 0, 0, 0)), "4f4597df-2933-41b9-aebf-d306d4fff05a" });

            migrationBuilder.InsertData(
               table: "FiscalYear",
               columns: new[] { "Name", "StartDate", "EndDate", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn", "IsCurrent" },
               values: new object[,]
               {
                    {"2024/2025", "2024-07-16", "2025-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2025/2026", "2025-07-16", "2026-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2026/2027", "2026-07-16", "2027-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2027/2028", "2027-07-16", "2028-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2028/2029", "2028-07-16", "2029-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2029/2030", "2029-07-16", "2030-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2030/2031", "2030-07-16", "2031-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2031/2032", "2031-07-16", "2032-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2032/2033", "2032-07-16", "2033-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2033/2034", "2033-07-16", "2034-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2034/2035", "2034-07-16", "2035-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2035/2036", "2035-07-16", "2036-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2036/2037", "2036-07-16", "2037-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2037/2038", "2037-07-16", "2038-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2038/2039", "2038-07-16", "2039-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2039/2040", "2039-07-16", "2040-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2040/2041", "2040-07-16", "2041-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2041/2042", "2041-07-16", "2042-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2042/2043", "2042-07-16", "2043-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2043/2044", "2043-07-16", "2044-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                    {"2044/2045", "2044-07-16", "2045-07-15", "02174cf0-9412-4cfe-afbf-59f706d72cf6", DateTimeOffset.Now, null, null, false},
                });
        }
/// <inheritdoc />
protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCurrent",
                table: "FiscalYear");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "PasswordResetTokenSentAt", "SecurityStamp" },
                values: new object[] { "8f7736b4-f824-493b-abd0-1bb5fb7a7a3e", "AQAAAAIAAYagAAAAEOdz4xjlx6OvHa0RmGAFRiV/zq2MOAfLJgDxeGVLjsgP+Agc8eM8q47AzqKttXZ52Q==", new DateTimeOffset(new DateTime(2024, 10, 23, 8, 4, 51, 386, DateTimeKind.Unspecified).AddTicks(3736), new TimeSpan(0, 0, 0, 0, 0)), "fc3ea37c-8280-4916-9e7d-424ee9325e19" });
        }
    }
}
