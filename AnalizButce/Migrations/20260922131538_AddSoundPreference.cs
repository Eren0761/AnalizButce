using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnalizButce.Migrations
{
    /// <inheritdoc />
    public partial class AddSoundPreference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSoundEnabled",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSoundEnabled",
                table: "Users");
        }
    }
}
