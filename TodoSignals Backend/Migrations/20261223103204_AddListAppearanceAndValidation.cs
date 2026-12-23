using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoSignals_Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddListAppearanceAndValidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Todo",
                table: "TodoTasks",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "TodoLists",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "BackgroundColor",
                table: "TodoLists",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: false,
                defaultValue: "#FFFDF5");

            migrationBuilder.AddColumn<int>(
                name: "FontSize",
                table: "TodoLists",
                type: "int",
                nullable: false,
                defaultValue: 14);

            migrationBuilder.AddColumn<int>(
                name: "X",
                table: "TodoLists",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Y",
                table: "TodoLists",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ZIndex",
                table: "TodoLists",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BackgroundColor",
                table: "TodoLists");

            migrationBuilder.DropColumn(
                name: "FontSize",
                table: "TodoLists");

            migrationBuilder.DropColumn(
                name: "X",
                table: "TodoLists");

            migrationBuilder.DropColumn(
                name: "Y",
                table: "TodoLists");

            migrationBuilder.DropColumn(
                name: "ZIndex",
                table: "TodoLists");

            migrationBuilder.AlterColumn<string>(
                name: "Todo",
                table: "TodoTasks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "TodoLists",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
