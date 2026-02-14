using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mis6.Migrations
{
    /// <inheritdoc />
    public partial class potential : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "kaName",
                table: "Films",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "kaIsCool",
                table: "Films",
                newName: "Year");

            migrationBuilder.RenameColumn(
                name: "kaDescription",
                table: "Films",
                newName: "Director1");

            migrationBuilder.RenameColumn(
                name: "kaID",
                table: "Films",
                newName: "ID");

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "Films",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Director2",
                table: "Films",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Director3",
                table: "Films",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Edited",
                table: "Films",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LentTo",
                table: "Films",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Films",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "Films",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Films");

            migrationBuilder.DropColumn(
                name: "Director2",
                table: "Films");

            migrationBuilder.DropColumn(
                name: "Director3",
                table: "Films");

            migrationBuilder.DropColumn(
                name: "Edited",
                table: "Films");

            migrationBuilder.DropColumn(
                name: "LentTo",
                table: "Films");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Films");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Films");

            migrationBuilder.RenameColumn(
                name: "Year",
                table: "Films",
                newName: "kaIsCool");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Films",
                newName: "kaName");

            migrationBuilder.RenameColumn(
                name: "Director1",
                table: "Films",
                newName: "kaDescription");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Films",
                newName: "kaID");
        }
    }
}
