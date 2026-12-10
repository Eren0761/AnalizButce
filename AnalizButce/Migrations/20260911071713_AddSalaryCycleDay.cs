using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnalizButce.Migrations
{
    /// <inheritdoc />
    public partial class AddSalaryCycleDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SalaryCycleDay",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SalaryCycleDay",
                table: "Users");
        }
    }
}
