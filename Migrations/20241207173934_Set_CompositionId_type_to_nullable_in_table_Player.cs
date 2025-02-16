using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CyberSportTeams.Migrations
{
    /// <inheritdoc />
    public partial class Set_CompositionId_type_to_nullable_in_table_Player : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Compositions_CompositionId",
                table: "Players");

            migrationBuilder.AlterColumn<int>(
                name: "CompositionId",
                table: "Players",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Compositions_CompositionId",
                table: "Players",
                column: "CompositionId",
                principalTable: "Compositions",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Compositions_CompositionId",
                table: "Players");

            migrationBuilder.AlterColumn<int>(
                name: "CompositionId",
                table: "Players",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Compositions_CompositionId",
                table: "Players",
                column: "CompositionId",
                principalTable: "Compositions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
