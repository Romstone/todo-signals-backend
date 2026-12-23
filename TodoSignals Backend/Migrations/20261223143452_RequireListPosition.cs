using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoSignals_Backend.Migrations
{
    /// <inheritdoc />
    public partial class RequireListPosition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                WITH Unplaced AS (
                    SELECT X, Y, ROW_NUMBER() OVER (PARTITION BY UserId ORDER BY Id) - 1 AS GridIndex
                    FROM TodoLists
                    WHERE X IS NULL OR Y IS NULL
                )
                UPDATE Unplaced
                SET X = (GridIndex % 3) * 374,
                    Y = (GridIndex / 3) * 320;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "Y",
                table: "TodoLists",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "X",
                table: "TodoLists",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Y",
                table: "TodoLists",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "X",
                table: "TodoLists",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
