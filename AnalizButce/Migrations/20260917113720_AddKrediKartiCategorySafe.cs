using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnalizButce.Migrations
{
    /// <inheritdoc />
    public partial class AddKrediKartiCategorySafe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedTime", "DeleteTime", "IpAddress", "IsActive", "IsIncome", "Name", "ProcessTime" },
                values: new object[] { 23, new DateTime(2026, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, true, false, "Kredi Kartı Harcamaları", new DateTime(2026, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 23);
        }
    }
}
