using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnalizButce.Migrations
{
    /// <inheritdoc />
    public partial class AddIsReadMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRead",
                table: "HelpMessages",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRead",
                table: "HelpMessages");
        }
    }
}
