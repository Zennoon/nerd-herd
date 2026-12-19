using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NerdHerdApi.Migrations
{
    /// <inheritdoc />
    public partial class ModifyDefaultAvatarId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "default_avatar_num",
                table: "nerds");

            migrationBuilder.AddColumn<string>(
                name: "default_avatar_name",
                table: "nerds",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "default_avatar_name",
                table: "nerds");

            migrationBuilder.AddColumn<int>(
                name: "default_avatar_num",
                table: "nerds",
                type: "integer",
                nullable: true);
        }
    }
}
