using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheraSync.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceTimestamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "IssuedAtUtc",
                table: "Invoices",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "PaidAtUtc",
                table: "Invoices",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IssuedAtUtc",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "PaidAtUtc",
                table: "Invoices");
        }
    }
}
